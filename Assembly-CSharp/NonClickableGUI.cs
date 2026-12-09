using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class NonClickableGUI : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private GameController gc;

	public Agent agent;

	public GameObject go;

	public int nonClickableGUIID;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.go = base.gameObject;
		GameController gameController = this.gc;
		int nonClickableGUICount = gameController.nonClickableGUICount;
		gameController.nonClickableGUICount = nonClickableGUICount + 1;
		this.nonClickableGUIID = nonClickableGUICount;
		if (this.gc.coopMode)
		{
			if (this.nonClickableGUIID == 0)
			{
				this.agent = this.gc.playerAgent2;
				return;
			}
			if (this.nonClickableGUIID == 1)
			{
				this.agent = this.gc.playerAgent;
				return;
			}
			if (this.nonClickableGUIID == 2)
			{
				this.agent = this.gc.playerAgent3;
				return;
			}
			if (this.nonClickableGUIID == 3)
			{
				this.agent = this.gc.playerAgent4;
			}
		}
	}

	private void Start()
	{
		if (this.agent == null)
		{
			this.agent = this.gc.playerAgent;
		}
	}

	public void RealStartB()
	{
	}

	public void OnPointerEnter(PointerEventData data)
	{
		this.agent.mainGUI.overNonClickableGUI = true;
	}

	public void OnPointerExit(PointerEventData data)
	{
		this.agent.mainGUI.overNonClickableGUI = false;
	}

	public void HideGUI()
	{
		this.go.SetActive(false);
	}

	public void ShowGUI()
	{
		this.go.SetActive(true);
	}
}
