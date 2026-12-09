using System;
using Microsoft.Xbox;
using UnityEngine;
using UnityEngine.UI;
using XGamingRuntime;

public class SampleInGamePurchasableItem : MonoBehaviour
{
	public Text titleUIElement;

	public Text priceUIElement;

	public Text ownedUIElement;

	private XStoreProduct storeProduct;

	public void UpdateUI(XStoreProduct product)
	{
		this.storeProduct = product;
		this.titleUIElement.text = this.storeProduct.Title;
		this.priceUIElement.text = this.storeProduct.Price.FormattedPrice;
		this.ownedUIElement.text = (this.storeProduct.IsInUserCollection ? "Owned" : "Not owned");
	}

	public void Purchase()
	{
		Gdk.Helpers.ShowPurchaseUIAsync(this.storeProduct, new ShowPurchaseUICallback(this.ShowPurchaseCallback));
	}

	public void ShowPurchaseCallback(int hresult, XStoreProduct product)
	{
		if (hresult >= 0)
		{
			Debug.Log("Purchased " + product.Title);
			return;
		}
		Debug.Log("Purchased failed. Error: " + hresult.ToString());
	}
}
