using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rewired.Glyphs
{
	[Serializable]
	public class SpriteGlyphSet : GlyphSet
	{
		[SerializeField]
		[Tooltip("The list of glyphs.")]
		private List<SpriteGlyphSet.Entry> _glyphs;

		public List<SpriteGlyphSet.Entry> glyphs
		{
			get
			{
				return this._glyphs;
			}
			set
			{
				this._glyphs = value;
			}
		}

		public override int glyphCount
		{
			get
			{
				if (this._glyphs == null)
				{
					return 0;
				}
				return this._glyphs.Count;
			}
		}

		public override GlyphSet.EntryBase GetEntry(int index)
		{
			if (this._glyphs == null)
			{
				return null;
			}
			if (index >= this._glyphs.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return this._glyphs[index];
		}

		[Serializable]
		public class Entry : GlyphSet.EntryBase<Sprite>
		{
		}
	}
}
