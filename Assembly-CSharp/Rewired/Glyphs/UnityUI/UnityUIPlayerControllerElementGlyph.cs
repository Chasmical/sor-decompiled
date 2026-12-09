using System;
using UnityEngine;

namespace Rewired.Glyphs.UnityUI
{
	[AddComponentMenu("Rewired/Glyphs/Unity UI/Unity UI Player Controller Element Glyph")]
	public class UnityUIPlayerControllerElementGlyph : UnityUIPlayerControllerElementGlyphBase
	{
		[SerializeField]
		[Tooltip("The Player id.")]
		private int _playerId;

		[SerializeField]
		[Tooltip("The Action name.")]
		private string _actionName;

		[NonSerialized]
		private int _actionId = -1;

		[NonSerialized]
		private bool _actionIdCached;

		public override int playerId
		{
			get
			{
				return this._playerId;
			}
			set
			{
				this._playerId = value;
			}
		}

		public override int actionId
		{
			get
			{
				if (!this._actionIdCached)
				{
					this.CacheActionId();
				}
				return this._actionId;
			}
			set
			{
				if (!ReInput.isReady)
				{
					return;
				}
				InputAction action = ReInput.mapping.GetAction(value);
				if (action == null)
				{
					Debug.LogError("Invalid Action id: " + value.ToString());
					return;
				}
				this._actionName = action.name;
				this.CacheActionId();
			}
		}

		public string actionName
		{
			get
			{
				return this._actionName;
			}
			set
			{
				this._actionName = value;
				this.CacheActionId();
			}
		}

		private void CacheActionId()
		{
			if (!ReInput.isReady)
			{
				return;
			}
			InputAction action = ReInput.mapping.GetAction(this._actionName);
			this._actionId = ((action != null) ? action.id : (-1));
			this._actionIdCached = true;
		}
	}
}
