using System;
using UnityEngine;

namespace Rewired.Glyphs
{
	public abstract class DefaultControllerElementGlyphSettingsBase : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("The Controller element glyph options.")]
		private ControllerElementGlyphSelectorOptions _options;

		[SerializeField]
		[Tooltip("The prefab used for each glyph or text object.")]
		private GameObject _glyphOrTextPrefab;

		public ControllerElementGlyphSelectorOptions options
		{
			get
			{
				return this._options;
			}
			set
			{
				this._options = value;
				this.SetDefaults();
			}
		}

		public GameObject glyphOrTextPrefab
		{
			get
			{
				return this._glyphOrTextPrefab;
			}
			set
			{
				this._glyphOrTextPrefab = value;
				this.SetDefaults();
			}
		}

		protected virtual void OnEnable()
		{
			this.SetDefaults();
		}

		protected virtual void OnDisable()
		{
		}

		protected virtual void SetDefaults()
		{
			this.SetDefaultOptions();
			this.SetDefaultGlyphOrTextPrefab();
		}

		protected virtual void SetDefaultOptions()
		{
			ControllerElementGlyphSelectorOptions.defaultOptions = this.options;
		}

		protected abstract void SetDefaultGlyphOrTextPrefab();
	}
}
