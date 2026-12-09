using System;
using Rewired.Glyphs.UnityUI;
using UnityEngine;

namespace Rewired.UI.ControlMapper
{
	[AddComponentMenu("")]
	public class InputFieldInfo : UIElementInfo
	{
		private int _actionElementMapId;

		private AxisRange _axisRange;

		public UnityUIControllerElementGlyph glyphOrText { get; set; }

		public int actionId { get; set; }

		public AxisRange axisRange
		{
			get
			{
				return this._axisRange;
			}
			set
			{
				this._axisRange = value;
				if (this.glyphOrText != null)
				{
					this.glyphOrText.axisRange = value;
				}
			}
		}

		public int actionElementMapId
		{
			get
			{
				return this._actionElementMapId;
			}
			set
			{
				this._actionElementMapId = value;
				if (this.glyphOrText != null)
				{
					this.glyphOrText.actionElementMap = ReInput.mapping.GetActionElementMap(value);
				}
			}
		}

		public ControllerType controllerType { get; set; }

		public int controllerId { get; set; }
	}
}
