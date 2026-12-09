using System;
using UnityEngine;

namespace Rewired.Glyphs
{
	[Serializable]
	public abstract class GlyphSet : ScriptableObject
	{
		[SerializeField]
		[Tooltip("A list of base keys. Final keys will be composed of base key + glyph key. Setting multiple base keys allows one glyph set to apply to multiple controllers, for example.")]
		private string[] _baseKeys;

		public string[] baseKeys
		{
			get
			{
				return this._baseKeys;
			}
			set
			{
				this._baseKeys = value;
			}
		}

		public abstract int glyphCount { get; }

		public abstract GlyphSet.EntryBase GetEntry(int index);

		[Serializable]
		public abstract class EntryBase
		{
			[SerializeField]
			private string _key;

			public string key
			{
				get
				{
					return this._key;
				}
				set
				{
					this._key = value;
				}
			}

			public abstract object GetValue();
		}

		[Serializable]
		public abstract class EntryBase<TValue> : GlyphSet.EntryBase
		{
			[SerializeField]
			private TValue _value;

			public TValue value
			{
				get
				{
					return this._value;
				}
				set
				{
					this._value = value;
				}
			}

			public override object GetValue()
			{
				return this._value;
			}
		}
	}
}
