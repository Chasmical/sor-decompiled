using System;
using System.Collections.Generic;
using Microsoft.Xbox;
using UnityEngine;
using XGamingRuntime;

public class StoreSampleLogic : MonoBehaviour
{
	public GameObject inGamePurchasableItemPrefab;

	public Transform canvasTransform;

	private void Start()
	{
	}

	public void ShowDLC()
	{
		Gdk.Helpers.GetAssociatedProductsAsync(new GetAssociatedProductsCallback(this.GetAssociatedProductsAsyncCallback));
	}

	public void GetAssociatedProductsAsyncCallback(int hresult, List<XStoreProduct> associatedProducts)
	{
		for (int i = 0; i < associatedProducts.Count; i++)
		{
			XStoreProduct xstoreProduct = associatedProducts[i];
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.inGamePurchasableItemPrefab);
			gameObject.transform.parent = this.canvasTransform;
			gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2((float)(i % 3 * 150 - 150), -150f * Mathf.Floor((float)(i / 3)) + 100f);
			gameObject.GetComponent<SampleInGamePurchasableItem>().UpdateUI(xstoreProduct);
		}
	}
}
