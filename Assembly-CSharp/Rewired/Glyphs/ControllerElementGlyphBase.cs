using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rewired.Glyphs
{
	public abstract class ControllerElementGlyphBase : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("If set, when glyph/text objects are created, they will be instantiated from this prefab. If left blank, the global default prefab will be used.")]
		private GameObject _glyphOrTextPrefab;

		[SerializeField]
		[Tooltip("Determines what types of objects are allowed.")]
		private ControllerElementGlyphBase.AllowedTypes _allowedTypes;

		[NonSerialized]
		private readonly List<ControllerElementGlyphBase.GlyphOrTextObject> _entries = new List<ControllerElementGlyphBase.GlyphOrTextObject>();

		[NonSerialized]
		private List<object> _tempGlyphs = new List<object>();

		[NonSerialized]
		private GameObject _lastGlyphOrTextPrefab;

		public virtual GameObject glyphOrTextPrefab
		{
			get
			{
				return this._glyphOrTextPrefab;
			}
			set
			{
				this._glyphOrTextPrefab = value;
				this.RequireRebuild();
			}
		}

		public virtual ControllerElementGlyphBase.AllowedTypes allowedTypes
		{
			get
			{
				return this._allowedTypes;
			}
			set
			{
				this._allowedTypes = value;
			}
		}

		protected List<ControllerElementGlyphBase.GlyphOrTextObject> entries
		{
			get
			{
				return this._entries;
			}
		}

		protected virtual void Awake()
		{
		}

		protected virtual void Start()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		protected virtual void Update()
		{
			if (!ReInput.isReady)
			{
				return;
			}
			if (this._lastGlyphOrTextPrefab != this.GetGlyphOrTextPrefabOrDefault())
			{
				this._lastGlyphOrTextPrefab = this.GetGlyphOrTextPrefabOrDefault();
				this.RequireRebuild();
			}
		}

		public virtual void RequireRebuild()
		{
			this.ClearObjects();
		}

		protected virtual void ClearObjects()
		{
			for (int i = 0; i < this._entries.Count; i++)
			{
				if (this._entries[i] != null)
				{
					this._entries[i].Destroy();
				}
			}
			this._entries.Clear();
			this.Hide();
		}

		protected virtual void EvaluateObjectVisibility()
		{
			for (int i = 0; i < this._entries.Count; i++)
			{
				if (this._entries[i] != null)
				{
					this._entries[i].HideIfIdle();
				}
			}
		}

		protected virtual void EvaluateObjectVisibility(Transform transform)
		{
			this.EvaluateObjectVisibility(transform, this._entries);
		}

		protected virtual void EvaluateObjectVisibility(Transform transform, List<ControllerElementGlyphBase.GlyphOrTextObject> entries)
		{
			if (transform == base.transform)
			{
				return;
			}
			bool flag = false;
			for (int i = 0; i < entries.Count; i++)
			{
				if (entries[i].isVisible)
				{
					flag = true;
				}
			}
			if (transform.gameObject.activeSelf != flag)
			{
				transform.gameObject.SetActive(flag);
			}
		}

		protected virtual int ShowGlyphsOrText(ActionElementMap actionElementMap, Transform parent, List<ControllerElementGlyphBase.GlyphOrTextObject> entries)
		{
			this._tempGlyphs.Clear();
			int num = 0;
			if (this.IsAllowed(ControllerElementGlyphBase.AllowedTypes.Glyphs) && ControllerElementGlyphBase.GetGlyphs(actionElementMap, this._tempGlyphs) > 0)
			{
				if (!this.CreateObjectsAsNeeded(parent, entries, this._tempGlyphs.Count))
				{
					return 0;
				}
				for (int i = 0; i < this._tempGlyphs.Count; i++)
				{
					entries[i].ShowGlyph(this._tempGlyphs[i]);
				}
				num += this._tempGlyphs.Count;
			}
			else if (this.IsAllowed(ControllerElementGlyphBase.AllowedTypes.Text) && actionElementMap != null)
			{
				if (!this.CreateObjectsAsNeeded(parent, entries, 1))
				{
					return 0;
				}
				entries[0].ShowText(actionElementMap.elementIdentifierName);
				num++;
			}
			return num;
		}

		protected virtual int ShowGlyphsOrText(ActionElementMap actionElementMap)
		{
			return this.ShowGlyphsOrText(actionElementMap, base.transform, this._entries);
		}

		protected virtual int ShowGlyphsOrText(ControllerElementIdentifier elementIdentifier, AxisRange axisRange, Transform parent, List<ControllerElementGlyphBase.GlyphOrTextObject> entries)
		{
			if (elementIdentifier == null)
			{
				return 0;
			}
			int num = 0;
			object glyph;
			if (this.IsAllowed(ControllerElementGlyphBase.AllowedTypes.Glyphs) && (glyph = elementIdentifier.GetGlyph(axisRange)) != null)
			{
				if (!this.CreateObjectsAsNeeded(parent, entries, 1))
				{
					return 0;
				}
				entries[0].ShowGlyph(glyph);
				num++;
			}
			else if (this.IsAllowed(ControllerElementGlyphBase.AllowedTypes.Text))
			{
				if (!this.CreateObjectsAsNeeded(parent, entries, 1))
				{
					return 0;
				}
				entries[0].ShowText(elementIdentifier.GetDisplayName(axisRange));
				num++;
			}
			return num;
		}

		protected virtual int ShowGlyphsOrText(ControllerElementIdentifier elementIdentifier, AxisRange axisRange)
		{
			return this.ShowGlyphsOrText(elementIdentifier, axisRange, base.transform, this._entries);
		}

		protected virtual void Hide()
		{
			for (int i = 0; i < this._entries.Count; i++)
			{
				if (this._entries[i] != null)
				{
					this._entries[i].Hide();
				}
			}
		}

		protected virtual GameObject GetGlyphOrTextPrefabOrDefault()
		{
			if (!(this._glyphOrTextPrefab != null))
			{
				return this.GetDefaultGlyphOrTextPrefab();
			}
			return this._glyphOrTextPrefab;
		}

		protected abstract GameObject GetDefaultGlyphOrTextPrefab();

		protected virtual bool CreateObjectsAsNeeded(Transform parent, List<ControllerElementGlyphBase.GlyphOrTextObject> entries, int count)
		{
			if (count <= 0)
			{
				return false;
			}
			GameObject glyphOrTextPrefabOrDefault = this.GetGlyphOrTextPrefabOrDefault();
			if (glyphOrTextPrefabOrDefault == null)
			{
				Debug.LogError("Rewired: Default prefab is null.");
				return false;
			}
			if (entries == null)
			{
				return false;
			}
			for (int i = entries.Count; i < count; i++)
			{
				GameObject gameObject = Object.Instantiate<GameObject>(glyphOrTextPrefabOrDefault);
				gameObject.name = "Object";
				gameObject.hideFlags = HideFlags.DontSave;
				gameObject.transform.SetParent(parent, false);
				GlyphOrTextBase component = gameObject.GetComponent<GlyphOrTextBase>();
				if (component == null)
				{
					string text = "Rewired: Prefab does not contain a ";
					Type typeFromHandle = typeof(GlyphOrTextBase);
					Debug.LogError(text + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + " component.");
					Object.Destroy(gameObject);
				}
				else
				{
					ControllerElementGlyphBase.GlyphOrTextObject glyphOrTextObject = new ControllerElementGlyphBase.GlyphOrTextObject(component);
					entries.Add(glyphOrTextObject);
					if (entries != this._entries)
					{
						this._entries.Add(glyphOrTextObject);
					}
				}
			}
			return true;
		}

		protected virtual bool IsAllowed(ControllerElementGlyphBase.AllowedTypes allowedType)
		{
			return this._allowedTypes == ControllerElementGlyphBase.AllowedTypes.All || allowedType == this._allowedTypes;
		}

		protected static int GetGlyphs(ActionElementMap actionElementMap, List<object> results)
		{
			if (actionElementMap == null)
			{
				return 0;
			}
			int num = 1;
			if (actionElementMap.hasModifiers)
			{
				if (actionElementMap.modifierKey1 != ModifierKey.None)
				{
					num++;
				}
				if (actionElementMap.modifierKey2 != ModifierKey.None)
				{
					num++;
				}
				if (actionElementMap.modifierKey3 != ModifierKey.None)
				{
					num++;
				}
			}
			if (actionElementMap.elementIdentifierGlyphCount != num)
			{
				return 0;
			}
			actionElementMap.GetElementIdentifierGlyphs(results);
			return num;
		}

		protected class GlyphOrTextObject
		{
			private GlyphOrTextBase _glyphOrText;

			private int _frame;

			private bool _isVisible;

			public virtual bool isVisible
			{
				get
				{
					return this._isVisible;
				}
				protected set
				{
					this._isVisible = value;
				}
			}

			public GlyphOrTextBase glyphOrText
			{
				get
				{
					return this._glyphOrText;
				}
				set
				{
					this._glyphOrText = value;
				}
			}

			public GlyphOrTextObject(GlyphOrTextBase glyphOrText)
			{
				this._glyphOrText = glyphOrText;
			}

			public virtual void ShowGlyph(object glyph)
			{
				if (this._glyphOrText == null)
				{
					return;
				}
				this._glyphOrText.ShowGlyph(glyph);
				this._frame = Time.frameCount;
				this._isVisible = true;
			}

			public virtual void ShowText(string text)
			{
				if (this._glyphOrText == null)
				{
					return;
				}
				this._glyphOrText.ShowText(text);
				this._frame = Time.frameCount;
				this._isVisible = true;
			}

			public virtual void Hide()
			{
				if (this._glyphOrText == null)
				{
					return;
				}
				if (!this._isVisible)
				{
					return;
				}
				this._glyphOrText.Hide();
				this._isVisible = false;
			}

			public virtual void HideIfIdle()
			{
				if (this._frame == Time.frameCount)
				{
					return;
				}
				this.Hide();
			}

			public virtual void Destroy()
			{
				if (this._glyphOrText == null)
				{
					return;
				}
				Object.Destroy(this._glyphOrText.gameObject);
				this._glyphOrText = null;
				this._isVisible = false;
			}
		}

		public enum AllowedTypes
		{
			All,
			Glyphs,
			Text
		}
	}
}
