using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
	[SerializeField]
	private EventSystem eventSystem;

	[SerializeField]
	private MenuController.NavigationMode navigationMode;

	[SerializeField]
	private bool circular;

	[SerializeField]
	private bool startingPoint;

	private List<Selectable> menuElements;

	private void Start()
	{
		this.BuildNavigation();
	}

	private void BuildNavigation()
	{
		this.FindMenuElements();
		this.CreateNavigation();
		if (this.startingPoint && this.menuElements.Count > 0)
		{
			Selectable selectable = this.menuElements.FirstOrDefault<Selectable>((Selectable e) => e.interactable);
			if (selectable != null)
			{
				this.eventSystem.SetSelectedGameObject(selectable.gameObject, new BaseEventData(this.eventSystem));
			}
			else
			{
				this.eventSystem.SetSelectedGameObject(this.menuElements[0].gameObject, new BaseEventData(this.eventSystem));
			}
		}
	}

	private void FindMenuElements()
	{
		this.menuElements = new List<Selectable>();
		IEnumerator enumerator = base.gameObject.transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Transform transform = (Transform)obj;
				Selectable component = transform.GetComponent<Selectable>();
				if (component != null)
				{
					this.menuElements.Add(component);
				}
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = enumerator as IDisposable) != null)
			{
				disposable.Dispose();
			}
		}
	}

	private void CreateNavigation()
	{
		for (int i = 0; i < this.menuElements.Count; i++)
		{
			Selectable selectable = null;
			Selectable selectable2 = null;
			this.FindNeighbours(i, ref selectable, ref selectable2);
			Navigation navigation;
			switch (this.navigationMode)
			{
			case MenuController.NavigationMode.Vertical:
				navigation = new Navigation
				{
					mode = Navigation.Mode.Explicit,
					selectOnUp = selectable2,
					selectOnDown = selectable
				};
				break;
			case MenuController.NavigationMode.Horizontal:
				navigation = new Navigation
				{
					mode = Navigation.Mode.Explicit,
					selectOnLeft = selectable2,
					selectOnRight = selectable
				};
				break;
			case MenuController.NavigationMode.HorizontalAndVertical:
			{
				Navigation navigation2 = default(Navigation);
				navigation2.mode = Navigation.Mode.Explicit;
				navigation2.selectOnLeft = selectable2;
				navigation2.selectOnRight = selectable;
				navigation = new Navigation
				{
					mode = Navigation.Mode.Explicit,
					selectOnUp = selectable2,
					selectOnDown = selectable
				};
				break;
			}
			default:
				navigation = new Navigation
				{
					mode = Navigation.Mode.Explicit
				};
				break;
			}
			this.menuElements[i].navigation = navigation;
		}
	}

	private void FindNeighbours(int i, ref Selectable next, ref Selectable previous)
	{
		int num = i + 1;
		int num2 = i - 1;
		if (this.circular)
		{
			num %= this.menuElements.Count;
			num2 = ((num2 >= 0) ? num2 : (this.menuElements.Count - 1));
			next = this.menuElements[num];
			previous = this.menuElements[num2];
		}
		else
		{
			if (num < this.menuElements.Count)
			{
				next = this.menuElements[num];
			}
			if (num2 >= 0)
			{
				previous = this.menuElements[num2];
			}
		}
	}

	public enum NavigationMode
	{
		Vertical,
		Horizontal,
		HorizontalAndVertical
	}
}
