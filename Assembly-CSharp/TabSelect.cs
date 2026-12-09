using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TabSelect : MonoBehaviour
{
	private EventSystem eventSystem;

	private void Start()
	{
		this.eventSystem = EventSystem.current;
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Tab) && this.eventSystem.currentSelectedGameObject)
		{
			Selectable component = this.eventSystem.currentSelectedGameObject.GetComponent<Selectable>();
			Selectable selectable = component.FindSelectableOnDown();
			if (selectable)
			{
				this.eventSystem.SetSelectedGameObject(selectable.gameObject);
			}
		}
	}
}
