using System;
using UnityEngine;

public class GUILabelFromText : MonoBehaviour
{
	public TextAsset textFile;

	public Vector2 position;

	private string text;

	private void Start()
	{
		this.text = this.textFile.text;
	}

	private void OnGUI()
	{
		GUI.Label(new Rect(this.position.x, this.position.y, 900f, 900f), this.text);
	}
}
