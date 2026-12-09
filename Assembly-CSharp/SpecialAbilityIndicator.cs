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
		this.ShowIndicator(myObject, specialAbilityType, string.Empty);
	}

	public void ShowIndicator(PlayfieldObject myObject, string specialAbilityType, string extraInfo)
	{
		if (this.playfieldObject != myObject || !this.image.enabled)
		{
			switch (specialAbilityType)
			{
			case "Chloroform":
				this.image.sprite = SpecialAbilityIndicator.chloroformSpr;
				break;
			case "Handcuffs":
				this.image.sprite = SpecialAbilityIndicator.arrestSpr;
				break;
			case "Bite":
				this.image.sprite = SpecialAbilityIndicator.biteSpr;
				break;
			case "Cannibalize":
				this.image.sprite = SpecialAbilityIndicator.cannibalizeSpr;
				break;
			case "Toss":
				this.image.sprite = SpecialAbilityIndicator.tossSpr;
				break;
			case "Possess":
				this.image.sprite = SpecialAbilityIndicator.possessSpr;
				break;
			case "Steal":
				this.image.sprite = SpecialAbilityIndicator.stealSpr;
				break;
			case "Enslave":
				this.image.sprite = SpecialAbilityIndicator.enslaveSpr;
				break;
			case "WaterCannon":
				this.image.sprite = SpecialAbilityIndicator.waterCannonSpr;
				break;
			case "MechTransform":
				this.image.sprite = SpecialAbilityIndicator.mechTransformSpr;
				break;
			}
			if (extraInfo != null)
			{
				if (extraInfo == "Innocent")
				{
					this.image.color = new Color32(byte.MaxValue, 128, 128, byte.MaxValue);
					goto IL_025B;
				}
				if (extraInfo == "Guilty")
				{
					this.image.color = Color.white;
					goto IL_025B;
				}
			}
			this.image.color = Color.white;
			IL_025B:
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
			}
			else
			{
				this.tr.position = new Vector3(this.playfieldObject.tr.position.x, this.playfieldObject.tr.position.y + 0.64f, this.playfieldObject.tr.position.z);
			}
		}
	}
}
