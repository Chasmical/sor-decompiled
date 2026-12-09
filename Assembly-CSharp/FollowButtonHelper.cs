using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class FollowButtonHelper : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
{
	public GameController gc;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public void OnPointerEnter(PointerEventData data)
	{
		this.gc.audioHandler.Play(this.gc.playerAgent, "MenuMove");
	}

	public void OnPointerExit(PointerEventData data)
	{
	}
}
