using System;
using System.Collections.Generic;
using Rewired.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace Rewired.UI.ControlMapper
{
	public static class UISelectionUtility
	{
		public static Selectable FindNextSelectable(Selectable selectable, Transform transform, List<Selectable> allSelectables, Vector3 direction)
		{
			RectTransform rectTransform = transform as RectTransform;
			if (rectTransform == null)
			{
				return null;
			}
			direction.Normalize();
			Vector2 vector = direction;
			Vector2 vector2 = UITools.GetPointOnRectEdge(rectTransform, vector);
			bool flag = vector == Vector2.right * -1f || vector == Vector2.right;
			float num = float.PositiveInfinity;
			float num2 = float.PositiveInfinity;
			Selectable selectable2 = null;
			Selectable selectable3 = null;
			Vector2 vector3 = vector2 + vector * 999999f;
			for (int i = 0; i < allSelectables.Count; i++)
			{
				Selectable selectable4 = allSelectables[i];
				if (!(selectable4 == selectable) && !(selectable4 == null) && selectable4.navigation.mode != Navigation.Mode.None && (selectable4.IsInteractable() || ReflectionTools.GetPrivateField<Selectable, bool>(selectable4, "m_GroupsAllowInteraction")))
				{
					RectTransform rectTransform2 = selectable4.transform as RectTransform;
					if (!(rectTransform2 == null))
					{
						Rect rect = UITools.InvertY(UITools.TransformRectTo(rectTransform2, transform, rectTransform2.rect));
						float num3;
						if (MathTools.LineIntersectsRect(vector2, vector3, rect, out num3))
						{
							if (flag)
							{
								num3 *= 0.25f;
							}
							if (num3 < num2)
							{
								num2 = num3;
								selectable3 = selectable4;
							}
						}
						Vector2 vector4 = UnityTools.TransformPoint(rectTransform2, transform, rectTransform2.rect.center) - vector2;
						if (Mathf.Abs(Vector2.Angle(vector, vector4)) <= 75f)
						{
							float sqrMagnitude = vector4.sqrMagnitude;
							if (sqrMagnitude < num)
							{
								num = sqrMagnitude;
								selectable2 = selectable4;
							}
						}
					}
				}
			}
			if (!(selectable3 != null) || !(selectable2 != null))
			{
				return selectable3 ?? selectable2;
			}
			if (num2 > num)
			{
				return selectable2;
			}
			return selectable3;
		}
	}
}
