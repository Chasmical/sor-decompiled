using System;
using System.Collections;
using UnityEngine;

public class tk2dUIDemo5Controller : tk2dUIBaseDemoController
{
	public tk2dUILayout prefabItem;

	public tk2dUIScrollableArea manualScrollableArea;

	public tk2dUILayout lastListItem;

	public tk2dUIScrollableArea autoScrollableArea;

	private void CustomizeListObject(Transform contentRoot)
	{
		string[] array = new string[] { "Ba", "Po", "Re", "Zu", "Meh", "Ra'", "B'k", "Adam", "Ben", "George" };
		string[] array2 = new string[]
		{
			"Hoopler", "Hysleria", "Yeinydd", "Nekmit", "Novanoid", "Toog1t", "Yboiveth", "Resaix", "Voquev", "Yimello",
			"Oleald", "Digikiki", "Nocobot", "Morath", "Toximble", "Rodrup", "Chillaid", "Brewtine", "Surogou", "Winooze",
			"Hendassa", "Ekcle", "Noelind", "Animepolis", "Tupress", "Jeren", "Yoffa", "Acaer"
		};
		string text = array[global::UnityEngine.Random.Range(0, array.Length)] + " " + array2[global::UnityEngine.Random.Range(0, array2.Length)];
		Color color = new Color32((byte)global::UnityEngine.Random.Range(192, 255), (byte)global::UnityEngine.Random.Range(192, 255), (byte)global::UnityEngine.Random.Range(192, 255), byte.MaxValue);
		contentRoot.Find("Name").GetComponent<tk2dTextMesh>().text = text;
		contentRoot.Find("HP").GetComponent<tk2dTextMesh>().text = "HP: " + global::UnityEngine.Random.Range(100, 512).ToString();
		contentRoot.Find("MP").GetComponent<tk2dTextMesh>().text = "MP: " + (global::UnityEngine.Random.Range(2, 40) * 10).ToString();
		contentRoot.Find("Portrait").GetComponent<tk2dBaseSprite>().color = color;
	}

	private void Start()
	{
		this.prefabItem.transform.parent = null;
		base.DoSetActive(this.prefabItem.transform, false);
		float num = 0f;
		float x = (this.prefabItem.GetMaxBounds() - this.prefabItem.GetMinBounds()).x;
		for (int i = 0; i < 10; i++)
		{
			tk2dUILayout tk2dUILayout = global::UnityEngine.Object.Instantiate<tk2dUILayout>(this.prefabItem);
			tk2dUILayout.transform.parent = this.manualScrollableArea.contentContainer.transform;
			tk2dUILayout.transform.localPosition = new Vector3(num, 0f, 0f);
			base.DoSetActive(tk2dUILayout.transform, true);
			this.CustomizeListObject(tk2dUILayout.transform);
			num += x;
		}
		this.lastListItem.transform.localPosition = new Vector3(num, this.lastListItem.transform.localPosition.y, 0f);
		num += (this.lastListItem.GetMaxBounds() - this.lastListItem.GetMinBounds()).x;
		this.manualScrollableArea.ContentLength = num;
		for (int j = 0; j < 10; j++)
		{
			tk2dUILayout tk2dUILayout2 = global::UnityEngine.Object.Instantiate<tk2dUILayout>(this.prefabItem);
			this.autoScrollableArea.ContentLayoutContainer.AddLayoutAtIndex(tk2dUILayout2, tk2dUILayoutItem.FixedSizeLayoutItem(), this.autoScrollableArea.ContentLayoutContainer.ItemCount - 1);
			base.DoSetActive(tk2dUILayout2.transform, true);
			this.CustomizeListObject(tk2dUILayout2.transform);
		}
	}

	private IEnumerator AddSomeItemsManual()
	{
		float x = this.lastListItem.transform.localPosition.x;
		float w = (this.prefabItem.GetMaxBounds() - this.prefabItem.GetMinBounds()).x;
		int numToAdd = global::UnityEngine.Random.Range(1, 5);
		int num;
		for (int i = 0; i < numToAdd; i = num)
		{
			tk2dUILayout tk2dUILayout = global::UnityEngine.Object.Instantiate<tk2dUILayout>(this.prefabItem);
			tk2dUILayout.transform.parent = this.manualScrollableArea.contentContainer.transform;
			tk2dUILayout.transform.localPosition = new Vector3(x, 0f, 0f);
			base.DoSetActive(tk2dUILayout.transform, true);
			this.CustomizeListObject(tk2dUILayout.transform);
			x += w;
			this.lastListItem.transform.localPosition = new Vector3(x, this.lastListItem.transform.localPosition.y, 0f);
			this.manualScrollableArea.ContentLength = x + (this.lastListItem.GetMaxBounds() - this.lastListItem.GetMinBounds()).x;
			yield return new WaitForSeconds(0.2f);
			num = i + 1;
		}
		yield break;
	}

	private IEnumerator AddSomeItemsAuto()
	{
		int numToAdd = global::UnityEngine.Random.Range(1, 5);
		int num;
		for (int i = 0; i < numToAdd; i = num)
		{
			tk2dUILayout tk2dUILayout = global::UnityEngine.Object.Instantiate<tk2dUILayout>(this.prefabItem);
			this.autoScrollableArea.ContentLayoutContainer.AddLayoutAtIndex(tk2dUILayout, tk2dUILayoutItem.FixedSizeLayoutItem(), this.autoScrollableArea.ContentLayoutContainer.ItemCount - 1);
			base.DoSetActive(tk2dUILayout.transform, true);
			this.CustomizeListObject(tk2dUILayout.transform);
			yield return new WaitForSeconds(0.2f);
			num = i + 1;
		}
		yield break;
	}
}
