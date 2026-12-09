using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Rewired.Demos
{
	[AddComponentMenu("")]
	[RequireComponent(typeof(RectTransform))]
	public sealed class UIPointer : UIBehaviour
	{
		[SerializeField]
		[Tooltip("Should the hardware pointer be hidden?")]
		private bool _hideHardwarePointer = true;

		[SerializeField]
		[Tooltip("Sets the pointer to the last sibling in the parent hierarchy. Do not enable this on multiple UIPointers under the same parent transform or they will constantly fight each other for dominance.")]
		private bool _autoSort = true;

		[NonSerialized]
		private RectTransform _canvasRectTransform;

		public bool autoSort
		{
			get
			{
				return this._autoSort;
			}
			set
			{
				if (value == this._autoSort)
				{
					return;
				}
				this._autoSort = value;
				if (value)
				{
					base.transform.SetAsLastSibling();
				}
			}
		}

		protected override void Awake()
		{
			base.Awake();
			Graphic[] componentsInChildren = base.GetComponentsInChildren<Graphic>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].raycastTarget = false;
			}
			if (this._hideHardwarePointer)
			{
				Cursor.visible = false;
			}
			if (this._autoSort)
			{
				base.transform.SetAsLastSibling();
			}
			this.GetDependencies();
		}

		private void Update()
		{
			if (this._autoSort && base.transform.GetSiblingIndex() < base.transform.parent.childCount - 1)
			{
				base.transform.SetAsLastSibling();
			}
		}

		protected override void OnTransformParentChanged()
		{
			base.OnTransformParentChanged();
			this.GetDependencies();
		}

		protected override void OnCanvasGroupChanged()
		{
			base.OnCanvasGroupChanged();
			this.GetDependencies();
		}

		public void OnScreenPositionChanged(Vector2 screenPosition)
		{
			if (this._canvasRectTransform == null)
			{
				return;
			}
			Rect rect = this._canvasRectTransform.rect;
			Vector2 vector = Camera.main.ScreenToViewportPoint(screenPosition);
			vector.x = vector.x * rect.width - this._canvasRectTransform.pivot.x * rect.width;
			vector.y = vector.y * rect.height - this._canvasRectTransform.pivot.y * rect.height;
			(base.transform as RectTransform).anchoredPosition = vector;
		}

		private void GetDependencies()
		{
			Canvas componentInChildren = base.transform.root.GetComponentInChildren<Canvas>();
			this._canvasRectTransform = ((componentInChildren != null) ? componentInChildren.GetComponent<RectTransform>() : null);
		}
	}
}
