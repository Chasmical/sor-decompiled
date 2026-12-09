using System;
using UnityEngine;

namespace Rewired.Glyphs
{
	public abstract class GlyphOrTextBase<TGlyphComponent, TGlyphGraphic, TTextComponent> : GlyphOrTextBase where TGlyphComponent : Behaviour where TGlyphGraphic : class where TTextComponent : Behaviour
	{
		[SerializeField]
		private TTextComponent _textComponent;

		[SerializeField]
		private TGlyphComponent _glyphComponent;

		public TTextComponent textComponent
		{
			get
			{
				return this._textComponent;
			}
			set
			{
				this._textComponent = value;
			}
		}

		public TGlyphComponent glyphComponent
		{
			get
			{
				return this._glyphComponent;
			}
			set
			{
				this._glyphComponent = value;
			}
		}

		protected abstract TGlyphGraphic glyphGraphic { get; set; }

		public override void ShowText(string text)
		{
			if (this._textComponent == null)
			{
				return;
			}
			if (!string.Equals(this.textString, text, StringComparison.Ordinal))
			{
				this.textString = text;
			}
			if (!this._textComponent.gameObject.activeSelf)
			{
				this._textComponent.gameObject.SetActive(true);
				if (!base.gameObject.activeSelf)
				{
					base.gameObject.SetActive(true);
				}
			}
			this.Hide(GlyphOrTextBase.TypeFlags.Glyph);
		}

		public override void ShowGlyph(object glyph)
		{
			if (glyph != null && !(glyph is TGlyphGraphic))
			{
				Debug.LogError("Rewired: Glyph does not implement " + typeof(TGlyphGraphic).Name + ".");
				return;
			}
			this.ShowGlyph((TGlyphGraphic)((object)glyph));
		}

		public virtual void ShowGlyph(TGlyphGraphic glyph)
		{
			if (this._glyphComponent == null)
			{
				return;
			}
			if (this.glyphGraphic != glyph)
			{
				this.glyphGraphic = glyph;
			}
			if (!this._glyphComponent.gameObject.activeSelf)
			{
				this._glyphComponent.gameObject.SetActive(true);
				if (!base.gameObject.activeSelf)
				{
					base.gameObject.SetActive(true);
				}
			}
			this.Hide(GlyphOrTextBase.TypeFlags.Text);
		}

		protected override void Hide(GlyphOrTextBase.TypeFlags flags)
		{
			if (this._textComponent != null && (flags & GlyphOrTextBase.TypeFlags.Text) != GlyphOrTextBase.TypeFlags.None && this._textComponent.gameObject.activeSelf)
			{
				this._textComponent.gameObject.SetActive(false);
			}
			if (this._glyphComponent != null && (flags & GlyphOrTextBase.TypeFlags.Glyph) != GlyphOrTextBase.TypeFlags.None && this._glyphComponent.gameObject.activeSelf)
			{
				this._glyphComponent.gameObject.SetActive(false);
			}
			if ((this._glyphComponent == null || !this._glyphComponent.gameObject.activeSelf) && (this._textComponent == null || !this._textComponent.gameObject.activeSelf))
			{
				base.gameObject.SetActive(false);
			}
		}
	}
}
