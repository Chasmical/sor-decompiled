using System;
using UnityEngine;

public class Test : MonoBehaviour
{
	[SerializeField]
	private SpriteRenderer sr;

	[SerializeField]
	private tk2dSpriteCollectionData scd;

	[SerializeField]
	private int spriteIndex;

	private void Awake()
	{
		this.sr = base.GetComponent<SpriteRenderer>();
		if (this.sr == null)
		{
			this.sr = base.gameObject.AddComponent<SpriteRenderer>();
		}
	}

	private void OnValidate()
	{
		if (this.scd == null || !this.scd.IsValidSpriteId(this.spriteIndex))
		{
			return;
		}
		Debug.Log("valid");
		tk2dSpriteDefinition tk2dSpriteDefinition = this.scd.spriteDefinitions[this.spriteIndex];
		Texture texture = this.scd.textures[0];
		Sprite sprite = Sprite.Create(texture as Texture2D, new Rect(0f, 0f, (float)texture.width, (float)texture.height), Vector2.zero);
	}
}
