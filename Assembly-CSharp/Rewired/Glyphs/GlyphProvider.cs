using System;
using System.Collections.Generic;
using System.Text;
using Rewired.Interfaces;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.Glyphs
{
	public class GlyphProvider : MonoBehaviour, IGlyphProvider
	{
		[SerializeField]
		[Tooltip("Determines if glyphs should be fetched immediately in bulk when available. If false, glyphs will be fetched when queried.")]
		private bool _prefetch;

		[SerializeField]
		[Tooltip("A list of glyph set collections. At least one collection must be assigned.")]
		private List<GlyphSetCollection> _glyphSetCollections;

		[NonSerialized]
		private readonly Dictionary<string, object> _glyphs = new Dictionary<string, object>();

		[NonSerialized]
		private bool _initialized;

		public bool prefetch
		{
			get
			{
				return this._prefetch;
			}
			set
			{
				this._prefetch = value;
				if (base.isActiveAndEnabled && ReInput.isReady && ReInput.glyphs.glyphProvider == this)
				{
					ReInput.glyphs.prefetch = value;
				}
			}
		}

		public List<GlyphSetCollection> glyphSetCollections
		{
			get
			{
				return this._glyphSetCollections;
			}
			set
			{
				this._glyphSetCollections = value;
				this.Reload();
			}
		}

		protected Dictionary<string, object> glyphs
		{
			get
			{
				return this._glyphs;
			}
		}

		protected virtual void OnEnable()
		{
			if (!this._initialized)
			{
				this.Initialize();
			}
			this.TrySetGlyphProvider();
		}

		protected virtual void OnDisable()
		{
			if (ReInput.isReady && ReInput.glyphs.glyphProvider == this)
			{
				ReInput.glyphs.glyphProvider = null;
			}
			ReInput.InitializedEvent -= this.TrySetGlyphProvider;
		}

		protected virtual void Update()
		{
		}

		protected virtual void TrySetGlyphProvider()
		{
			ReInput.InitializedEvent -= this.TrySetGlyphProvider;
			ReInput.InitializedEvent += this.TrySetGlyphProvider;
			if (!ReInput.isReady)
			{
				return;
			}
			if (!UnityTools.IsNullOrDestroyed<IGlyphProvider>(ReInput.glyphs.glyphProvider))
			{
				Debug.LogWarning("Rewired: A glyph provider is already set. Only one glyph provider can exist at a time.");
				return;
			}
			ReInput.glyphs.glyphProvider = this;
			ReInput.glyphs.prefetch = this._prefetch;
		}

		protected virtual bool Initialize()
		{
			this._initialized = false;
			if (this._glyphSetCollections == null)
			{
				return false;
			}
			this._glyphs.Clear();
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this._glyphSetCollections.Count; i++)
			{
				GlyphSetCollection glyphSetCollection = this._glyphSetCollections[i];
				if (!(glyphSetCollection == null))
				{
					foreach (GlyphSet glyphSet in glyphSetCollection.IterateSetsRecursively())
					{
						if (!(glyphSet == null) && glyphSet.baseKeys != null)
						{
							int num = glyphSet.baseKeys.Length;
							for (int j = 0; j < num; j++)
							{
								if (!string.IsNullOrEmpty(glyphSet.baseKeys[j]))
								{
									int glyphCount = glyphSet.glyphCount;
									for (int k = 0; k < glyphCount; k++)
									{
										GlyphSet.EntryBase entry = glyphSet.GetEntry(k);
										if (entry != null && !string.IsNullOrEmpty(entry.key) && entry.GetValue() != null)
										{
											stringBuilder.Append(glyphSet.baseKeys[j]);
											stringBuilder.Append('/');
											stringBuilder.Append(entry.key);
											string text = stringBuilder.ToString();
											stringBuilder.Length = 0;
											if (this._glyphs.ContainsKey(text))
											{
												Debug.LogError("Rewired: Duplicate glyph key found: " + text);
											}
											else
											{
												this._glyphs.Add(text, entry.GetValue());
											}
										}
									}
								}
							}
						}
					}
				}
			}
			this._initialized = true;
			return true;
		}

		public void Reload()
		{
			this.Initialize();
			if (base.isActiveAndEnabled && ReInput.isReady && ReInput.glyphs.glyphProvider == this)
			{
				ReInput.glyphs.Reload();
			}
		}

		bool IGlyphProvider.TryGetGlyph(string key, out object result)
		{
			if (!this._initialized)
			{
				result = null;
				return false;
			}
			return this._glyphs.TryGetValue(key, out result);
		}
	}
}
