using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Light2D.Examples
{
	public class UICustomSlider : MonoBehaviour, IDragHandler, IEndDragHandler, IEventSystemHandler
	{
		[SerializeField]
		private Vector2 _minPos;

		[SerializeField]
		private Vector2 _maxPos;

		public float Value { get; private set; }

		private void Awake()
		{
			this._minPos = base.transform.TransformPoint(this._minPos);
			this._maxPos = base.transform.TransformPoint(this._maxPos);
		}

		public void OnDrag(PointerEventData eventData)
		{
			Vector2 vector = (this._maxPos - this._minPos) / 2f;
			Vector2 vector2 = Vector3.Project(eventData.position - this._minPos, this._maxPos - this._minPos);
			bool flag = vector2.sqrMagnitude < (vector2 - (this._maxPos - this._minPos)).sqrMagnitude;
			if ((vector2 - vector).sqrMagnitude > vector.sqrMagnitude)
			{
				vector2 = ((!flag) ? (this._maxPos - this._minPos) : Vector2.zero);
			}
			this.Value = (vector2 - vector).magnitude / vector.magnitude * (float)((!flag) ? 1 : (-1));
			vector2 += this._minPos;
			base.transform.position = vector2;
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			base.transform.position = (this._minPos + this._maxPos) / 2f;
			this.Value = 0f;
		}
	}
}
