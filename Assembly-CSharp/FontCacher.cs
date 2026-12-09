using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FontCacher : MonoBehaviour
{
	public Text TextField;

	public string CustomGlyphs;

	protected void Awake()
	{
		if (this.TextField == null)
		{
			this.TextField = base.gameObject.GetComponent<Text>();
		}
		base.StartCoroutine(this.CacheFont());
	}

	protected IEnumerator CacheFont()
	{
		string text = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-_+=~`[]{}|\\:;\"'<>,.?/ ";
		Font font = this.TextField.font;
		font.RequestCharactersInTexture(text, this.TextField.fontSize, this.TextField.fontStyle);
		yield break;
	}
}
