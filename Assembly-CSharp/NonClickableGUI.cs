using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class NonClickableGUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
{
	private GameController gc;

	public Agent agent;

	public GameObject go;

	public int nonClickableGUIID;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.go = base.gameObject;
		this.nonClickableGUIID = this.gc.nonClickableGUICount++;
		if (this.gc.coopMode)
		{
			if (this.nonClickableGUIID == 0)
			{
				this.agent = this.gc.playerAgent2;
			}
			else if (this.nonClickableGUIID == 1)
			{
				this.agent = this.gc.playerAgent;
			}
			else if (this.nonClickableGUIID == 2)
			{
				this.agent = this.gc.playerAgent3;
			}
			else if (this.nonClickableGUIID == 3)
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
		if (this.agent == null)
		{
			this.agent = this.gc.playerAgent;
		}
		if (this.gc.coopMode)
		{
			if (this.nonClickableGUIID == 0)
			{
				this.agent = this.gc.playerAgent2;
			}
			else if (this.nonClickableGUIID == 1)
			{
				this.agent = this.gc.playerAgent;
			}
			else if (this.nonClickableGUIID == 2)
			{
				this.agent = this.gc.playerAgent3;
			}
			else if (this.nonClickableGUIID == 3)
			{
				this.agent = this.gc.playerAgent4;
			}
		}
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
