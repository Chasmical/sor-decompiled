using System;
using UnityEngine;

namespace Light2D.Examples
{
	[ExecuteInEditMode]
	public class SortingOrderSetter : MonoBehaviour
	{
		public int SortingOrder;

		private void Awake()
		{
			this.Set();
		}

		private void OnEnable()
		{
			this.Set();
		}

		private void Start()
		{
			this.Set();
		}

		public void Set()
		{
			Renderer[] componentsInChildren = base.GetComponentsInChildren<Renderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].sortingOrder = this.SortingOrder;
			}
		}
	}
}
