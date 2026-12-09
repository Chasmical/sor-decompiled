using System;
using UnityEngine;

namespace Rewired.Glyphs
{
	[Serializable]
	public class ControllerElementGlyphSelectorOptions
	{
		[SerializeField]
		[Tooltip("Determines if the Player's last active controller is used for glyph selection.")]
		private bool _useLastActiveController = true;

		[SerializeField]
		[Tooltip("List of controller type priority. First in list corresponds to highest priority. This determines which controller types take precedence when displaying glyphs. If use last active controller is enabled, the active controller will always take priority, however, if there is no last active controller, selection will fall back based on this priority. In addition, keyboard and mouse are treated as a single controller for the purposes of glyph handling, so to prioritze keyboard over mouse or vice versa, the one that is lower in the list will take precedence.")]
		private ControllerType[] _controllerTypeOrder = new ControllerType[]
		{
			ControllerType.Joystick,
			ControllerType.Custom,
			ControllerType.Mouse,
			ControllerType.Keyboard
		};

		private static ControllerElementGlyphSelectorOptions s_defaultOptions;

		public bool useLastActiveController
		{
			get
			{
				return this._useLastActiveController;
			}
			set
			{
				this._useLastActiveController = value;
			}
		}

		public ControllerType[] controllerTypeOrder
		{
			get
			{
				return this._controllerTypeOrder;
			}
			set
			{
				this._controllerTypeOrder = value;
			}
		}

		public virtual bool TryGetControllerTypeOrder(int index, out ControllerType controllerType)
		{
			if (index >= this._controllerTypeOrder.Length)
			{
				controllerType = ControllerType.Keyboard;
				return false;
			}
			controllerType = this._controllerTypeOrder[index];
			return true;
		}

		public static ControllerElementGlyphSelectorOptions defaultOptions
		{
			get
			{
				if (ControllerElementGlyphSelectorOptions.s_defaultOptions == null)
				{
					return ControllerElementGlyphSelectorOptions.s_defaultOptions = new ControllerElementGlyphSelectorOptions();
				}
				return ControllerElementGlyphSelectorOptions.s_defaultOptions;
			}
			set
			{
				ControllerElementGlyphSelectorOptions.s_defaultOptions = value;
			}
		}
	}
}
