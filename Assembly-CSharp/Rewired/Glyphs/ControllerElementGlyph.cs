using System;

namespace Rewired.Glyphs
{
	public abstract class ControllerElementGlyph : ControllerElementGlyphBase
	{
		[NonSerialized]
		private ActionElementMap _actionElementMap;

		[NonSerialized]
		private ControllerElementIdentifier _controllerElementIdentifier;

		[NonSerialized]
		private AxisRange _axisRange;

		public ActionElementMap actionElementMap
		{
			get
			{
				return this._actionElementMap;
			}
			set
			{
				this._actionElementMap = value;
			}
		}

		public ControllerElementIdentifier controllerElementIdentifier
		{
			get
			{
				return this._controllerElementIdentifier;
			}
			set
			{
				this._controllerElementIdentifier = value;
			}
		}

		public AxisRange axisRange
		{
			get
			{
				return this._axisRange;
			}
			set
			{
				this._axisRange = value;
			}
		}

		protected override void Update()
		{
			base.Update();
			if (!ReInput.isReady)
			{
				return;
			}
			if (this._actionElementMap == null && this.controllerElementIdentifier == null)
			{
				this.Hide();
				return;
			}
			if (this.actionElementMap != null)
			{
				this.ShowGlyphsOrText(this._actionElementMap);
			}
			else if (this.controllerElementIdentifier != null)
			{
				this.ShowGlyphsOrText(this._controllerElementIdentifier, this.axisRange);
			}
			this.EvaluateObjectVisibility();
		}
	}
}
