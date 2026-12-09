using System;
using System.Collections;
using UnityEngine;

public class ShaderPropertyChangerGroup : MonoBehaviour
{
	public GameObject targetObjectGroup;

	private Texture2D Image;

	public string PropertyName;

	private WWW www;

	public string path;

	private IEnumerator Start()
	{
		this.path = "file:///" + this.path;
		this.www = new WWW(this.path);
		yield return this.www;
		this.Image = this.www.texture;
		this.replaceLightMap(this.targetObjectGroup, this.Image, this.PropertyName);
		yield break;
	}

	private void replaceLightMap(GameObject obj, Texture2D tex, string property)
	{
		for (int i = 0; i < obj.transform.childCount; i++)
		{
			Transform child = obj.transform.GetChild(i);
			GameObject gameObject = child.gameObject;
			MonoBehaviour.print(string.Concat(new object[] { "Changing ", property, " Property of Game Object ", gameObject }));
			gameObject.GetComponent<Renderer>().material.SetTexture(property, tex);
		}
	}

	private void Update()
	{
	}

	private void OnDrawGizmos()
	{
		MonoBehaviour.print("Please make sure the following fields are correct:\n");
		MonoBehaviour.print("1) Object assigned in the Inspector\n");
		MonoBehaviour.print("2) Please check the path of the Texture assigned\n");
		MonoBehaviour.print("3) Property name must be as it is in the shader");
		MonoBehaviour.print("Please read documentation for more detailed explanation");
	}
}
