using System;
using UnityEngine;
using UnityEngine.UI;

public class SpecialAbilityIndicator : MonoBehaviour
{
	private GameController gc;

	private GameResources gr;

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

	public static Sprite cannibalizeSpr;

	public static Sprite tossSpr;

	public static Sprite possessSpr;

	public static Sprite stealSpr;

	public static Sprite enslaveSpr;

	public static Sprite waterCannonSpr;

	public static Sprite mechTransformSpr;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		SpecialAbilityIndicator.chloroformSpr = this.gr.itemDic["ChloroformHankie"];
		SpecialAbilityIndicator.arrestSpr = this.gr.itemDic["Handcuffs"];
		SpecialAbilityIndicator.biteSpr = this.gr.itemDic["Bite"];
		SpecialAbilityIndicator.cannibalizeSpr = this.gr.itemDic["Cannibalize"];
		SpecialAbilityIndicator.tossSpr = this.gr.itemDic["Toss"];
		SpecialAbilityIndicator.possessSpr = this.gr.itemDic["Possess"];
		SpecialAbilityIndicator.stealSpr = this.gr.itemDic["StealingGlove"];
		SpecialAbilityIndicator.enslaveSpr = this.gr.itemDic["Enslave"];
		SpecialAbilityIndicator.waterCannonSpr = this.gr.itemDic["WaterCannon"];
		SpecialAbilityIndicator.mechTransformSpr = this.gr.itemDic["MechTransformIndicator"];
		this.animator = base.GetComponent<Animator>();
		this.tr = base.transform;
		this.image = base.transform.GetChild(0).GetComponent<Image>();
		this.image.enabled = false;
		this.animator.enabled = false;
	}

	public void ShowIndicator(PlayfieldObject myObject, string specialAbilityType)
	{
		this.ShowIndicator(myObject, specialAbilityType, "");
	}

	public void ShowIndicator(PlayfieldObject myObject, string specialAbilityType, string extraInfo)
	{
		if (this.playfieldObject != myObject || !this.image.enabled)
		{
			if (specialAbilityType != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(specialAbilityType);
				if (num <= 2061591163U)
				{
					if (num <= 498879471U)
					{
						if (num != 375072429U)
						{
							if (num == 498879471U)
							{
								if (specialAbilityType == "Bite")
								{
									this.image.sprite = SpecialAbilityIndicator.biteSpr;
								}
							}
						}
						else if (specialAbilityType == "WaterCannon")
						{
							this.image.sprite = SpecialAbilityIndicator.waterCannonSpr;
						}
					}
					else if (num != 897408417U)
					{
						if (num != 1933255657U)
						{
							if (num == 2061591163U)
							{
								if (specialAbilityType == "Cannibalize")
								{
									this.image.sprite = SpecialAbilityIndicator.cannibalizeSpr;
								}
							}
						}
						else if (specialAbilityType == "Handcuffs")
						{
							this.image.sprite = SpecialAbilityIndicator.arrestSpr;
						}
					}
					else if (specialAbilityType == "Enslave")
					{
						this.image.sprite = SpecialAbilityIndicator.enslaveSpr;
					}
				}
				else if (num <= 3200209426U)
				{
					if (num != 3040901632U)
					{
						if (num == 3200209426U)
						{
							if (specialAbilityType == "Toss")
							{
								this.image.sprite = SpecialAbilityIndicator.tossSpr;
							}
						}
					}
					else if (specialAbilityType == "Steal")
					{
						this.image.sprite = SpecialAbilityIndicator.stealSpr;
					}
				}
				else if (num != 3428428504U)
				{
					if (num != 3474116847U)
					{
						if (num == 4209763930U)
						{
							if (specialAbilityType == "Chloroform")
							{
								this.image.sprite = SpecialAbilityIndicator.chloroformSpr;
							}
						}
					}
					else if (specialAbilityType == "Possess")
					{
						this.image.sprite = SpecialAbilityIndicator.possessSpr;
					}
				}
				else if (specialAbilityType == "MechTransform")
				{
					this.image.sprite = SpecialAbilityIndicator.mechTransformSpr;
				}
			}
			if (extraInfo != null)
			{
				if (extraInfo == "Innocent")
				{
					this.image.color = new Color32(byte.MaxValue, 128, 128, byte.MaxValue);
					goto IL_02AD;
				}
				if (extraInfo == "Guilty")
				{
					this.image.color = Color.white;
					goto IL_02AD;
				}
			}
			this.image.color = Color.white;
			IL_02AD:
			this.image.enabled = true;
			this.playfieldObject = myObject;
			this.animator.enabled = true;
			this.animator.Play("SpecialAbilityPopup", 0, 0f);
		}
	}

	public void Revert()
	{
		this.image.enabled = false;
		this.animator.enabled = false;
		this.playfieldObject = null;
	}

	private void LateUpdate()
	{
		if (this.image.enabled)
		{
			if (this.playfieldObject.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)this.playfieldObject;
				this.tr.position = new Vector3(this.playfieldObject.tr.position.x, this.playfieldObject.tr.position.y + 0.8f * agent.agentSpriteTransform.localScale.x, this.playfieldObject.tr.position.z);
				return;
			}
			this.tr.position = new Vector3(this.playfieldObject.tr.position.x, this.playfieldObject.tr.position.y + 0.64f, this.playfieldObject.tr.position.z);
		}
	}
}
