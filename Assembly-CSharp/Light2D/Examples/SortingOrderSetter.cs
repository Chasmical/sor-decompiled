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
			foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>())
			{
				renderer.sortingOrder = this.SortingOrder;
			}
		}
	}
}
