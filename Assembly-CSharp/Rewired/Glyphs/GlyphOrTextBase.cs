using System;
using UnityEngine;

namespace Rewired.Glyphs
{
	public abstract class GlyphOrTextBase : MonoBehaviour
	{
		protected abstract string textString { get; set; }

		public abstract void ShowText(string text);

		public abstract void ShowGlyph(object glyph);

		public virtual void Hide()
		{
			this.Hide(GlyphOrTextBase.TypeFlags.All);
		}

		protected abstract void Hide(GlyphOrTextBase.TypeFlags flags);

		[Flags]
		protected enum TypeFlags
		{
			None = 0,
			Glyph = 1,
			Text = 2,
			All = -1
		}
	}
}
