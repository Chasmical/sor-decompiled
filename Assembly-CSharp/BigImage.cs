using System;
using UnityEngine;
using UnityEngine.UI;

public class BigImage : MonoBehaviour
{
	public GameController gc;

	public Image myImage;

	public Text myText;

	public PlayfieldObject otherObject;

	public RectTransform rectTransform;

	public Agent agent;

	private Image backgroundImage;

	private Image panelEdges;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.myText = base.transform.Find("Text").GetComponent<Text>();
		this.myImage = base.transform.Find("Image").GetComponent<Image>();
		this.myText.text = string.Empty;
	}

	public void RealStart()
	{
		this.agent = base.transform.GetComponentInParent<MainGUI>().agent;
		this.backgroundImage = base.transform.Find("Background").GetComponent<Image>();
		this.panelEdges = base.transform.Find("PanelEdges").GetComponent<Image>();
		if (this.gc.fourPlayerMode)
		{
			this.myText = base.transform.Find("ScrollViewBigImage").transform.Find("DetailsText").GetComponent<Text>();
			this.backgroundImage.GetComponent<RectTransform>().sizeDelta = new Vector2(this.backgroundImage.GetComponent<RectTransform>().sizeDelta.x, 504f);
			this.panelEdges.GetComponent<RectTransform>().sizeDelta = new Vector2(this.panelEdges.GetComponent<RectTransform>().sizeDelta.x, 504f);
			this.backgroundImage.GetComponent<RectTransform>().localPosition = new Vector2(this.backgroundImage.GetComponent<RectTransform>().localPosition.x, 210f);
			this.myText.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 1f);
			this.backgroundImage.rectTransform.localPosition = new Vector2(this.backgroundImage.rectTransform.localPosition.x, 210f);
			this.panelEdges.rectTransform.localPosition = new Vector2(this.panelEdges.rectTransform.localPosition.x, 210f);
			if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
			{
				base.transform.localPosition = new Vector2(base.transform.localPosition.x, 60f);
			}
			else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
			{
				base.transform.localPosition = new Vector2(base.transform.localPosition.x, -464f);
			}
		}
		else
		{
			base.transform.Find("ScrollViewBigImage").gameObject.SetActive(false);
			base.transform.Find("ScrollbarBigImage").gameObject.SetActive(false);
		}
		if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.specialCharacterSizeFitting)
		{
			this.myText.resizeTextForBestFit = false;
		}
	}

	public void RealStartB()
	{
		this.agent = base.transform.GetComponentInParent<MainGUI>().agent;
	}
}
