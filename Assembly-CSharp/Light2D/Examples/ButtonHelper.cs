using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Light2D.Examples
{
	public class ButtonHelper : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		public bool IsPressed { get; private set; }

		public void OnPointerDown(PointerEventData eventData)
		{
			this.IsPressed = true;
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			this.IsPressed = false;
		}
	}
}
