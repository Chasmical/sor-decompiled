using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rewired.Glyphs.UnityUI
{
	public abstract class UnityUIPlayerControllerElementGlyphBase : UnityUIControllerElementGlyphBase
	{
		[SerializeField]
		[Tooltip("Optional reference to an object that defines options. If blank, the global default options will be used.")]
		private ControllerElementGlyphSelectorOptionsSOBase _options;

		[SerializeField]
		[Tooltip("The range of the Action for which to show glyphs / text. This determines whether to show the glyph for an axis-type Action (ex: Move Horizontal), or the positive/negative pole of an Action (ex: Move Right). For button-type Actions, Full and Positive are equivalent.")]
		private AxisRange _actionRange;

		[SerializeField]
		[Tooltip("Optional parent Transform of the first group of instantiated glyph / text objects. If an axis-type Action is bound to multiple elements, the glyphs bound to the negative pole of the Action will be instantiated under this Transform. This allows you to separate negative and positive groups in order to stack glyph groups horizontally or vertically, for example. If an Action is only bound to one element, the glyph will be instantiated under this transform. If blank, objects will be created as children of this object's Transform.")]
		private Transform _group1;

		[SerializeField]
		[Tooltip("Optional parent Transform of the second group of instantiated glyph / text objects. If an axis-type Action is bound to multiple elements, the glyphs bound to the positive pole of the Action will be instantiated under this Transform. This allows you to separate negative and positive groups in order to stack glyph groups horizontally or vertically, for example. If an Action is only bound to one element, the glyph will be instantiated under group1 instead. If blank, objects will be created as children of either group1 if set or the object's Transform.")]
		private Transform _group2;

		[NonSerialized]
		private List<ActionElementMap> _tempAems = new List<ActionElementMap>();

		[NonSerialized]
		private List<ActionElementMap> _tempCombinedElementAems = new List<ActionElementMap>();

		[NonSerialized]
		private readonly List<ControllerElementGlyphBase.GlyphOrTextObject> _group1Objects = new List<ControllerElementGlyphBase.GlyphOrTextObject>();

		[NonSerialized]
		private readonly List<ControllerElementGlyphBase.GlyphOrTextObject> _group2Objects = new List<ControllerElementGlyphBase.GlyphOrTextObject>();

		public virtual ControllerElementGlyphSelectorOptionsSOBase options
		{
			get
			{
				return this._options;
			}
			set
			{
				this._options = value;
				this.RequireRebuild();
			}
		}

		public abstract int playerId { get; set; }

		public abstract int actionId { get; set; }

		public virtual AxisRange actionRange
		{
			get
			{
				return this._actionRange;
			}
			set
			{
				this._actionRange = value;
			}
		}

		public virtual Transform group1
		{
			get
			{
				return this._group1;
			}
			set
			{
				this._group1 = value;
				this.RequireRebuild();
			}
		}

		public virtual Transform group2
		{
			get
			{
				return this._group2;
			}
			set
			{
				this._group2 = value;
				this.RequireRebuild();
			}
		}

		protected virtual bool isMousePrioritizedOverKeyboard
		{
			get
			{
				int num = 0;
				ControllerType controllerType;
				while (this.TryGetControllerTypeOrder(num, out controllerType))
				{
					if (controllerType == ControllerType.Mouse)
					{
						return true;
					}
					if (controllerType == ControllerType.Keyboard)
					{
						return false;
					}
					num++;
				}
				return false;
			}
		}

		protected virtual bool TryGetControllerTypeOrder(int index, out ControllerType controllerType)
		{
			return this.GetOptionsOrDefault().TryGetControllerTypeOrder(index, out controllerType);
		}

		protected override void Update()
		{
			base.Update();
			if (!ReInput.isReady)
			{
				return;
			}
			ActionElementMap actionElementMap;
			ActionElementMap actionElementMap2;
			if (!GlyphTools.TryGetActionElementMaps(this.playerId, this.actionId, this.actionRange, this.GetOptionsOrDefault(), this._tempAems, out actionElementMap, out actionElementMap2))
			{
				this.Hide();
				return;
			}
			if (actionElementMap != null && actionElementMap2 != null)
			{
				this.ShowSplitAxisBindings(actionElementMap, actionElementMap2);
				return;
			}
			if (actionElementMap != null)
			{
				this.ShowBinding(actionElementMap);
				return;
			}
			if (actionElementMap2 != null)
			{
				this.ShowBinding(actionElementMap2);
			}
		}

		protected override void ClearObjects()
		{
			this._group1Objects.Clear();
			this._group2Objects.Clear();
			base.ClearObjects();
		}

		protected virtual bool ShowBinding(ActionElementMap actionElementMap)
		{
			if (actionElementMap == null)
			{
				return false;
			}
			int num = this.ShowGlyphsOrText(actionElementMap, this.GetObjectGroupTransform(0), this._group1Objects);
			this.EvaluateObjectVisibility();
			return num > 0;
		}

		protected virtual bool ShowSplitAxisBindings(ActionElementMap negativeAem, ActionElementMap positiveAem)
		{
			if (negativeAem == null && positiveAem == null)
			{
				return false;
			}
			int num = 0;
			if (negativeAem != null && positiveAem != null)
			{
				this._tempCombinedElementAems.Clear();
				this._tempCombinedElementAems.Add(negativeAem);
				this._tempCombinedElementAems.Add(positiveAem);
				num = this.ShowGlyphsOrText(this._tempCombinedElementAems, this.GetObjectGroupTransform(0), this._group1Objects);
			}
			if (num == 0)
			{
				num += this.ShowGlyphsOrText(negativeAem, this.GetObjectGroupTransform(0), this._group1Objects);
				num += this.ShowGlyphsOrText(positiveAem, this.GetObjectGroupTransform(1), this._group2Objects);
			}
			this.EvaluateObjectVisibility();
			return num > 0;
		}

		protected override void EvaluateObjectVisibility()
		{
			base.EvaluateObjectVisibility();
			Transform objectGroupTransform = this.GetObjectGroupTransform(0);
			Transform objectGroupTransform2 = this.GetObjectGroupTransform(1);
			if (objectGroupTransform == objectGroupTransform2)
			{
				this.EvaluateObjectVisibility(objectGroupTransform);
				return;
			}
			this.EvaluateObjectVisibility(objectGroupTransform, this._group1Objects);
			this.EvaluateObjectVisibility(objectGroupTransform2, this._group2Objects);
		}

		protected virtual int ShowGlyphsOrText(IList<ActionElementMap> bindings, Transform parent, List<ControllerElementGlyphBase.GlyphOrTextObject> objects)
		{
			if (bindings == null)
			{
				return 0;
			}
			object obj;
			if (this.IsAllowed(ControllerElementGlyphBase.AllowedTypes.Glyphs) && ActionElementMap.TryGetCombinedElementIdentifierGlyph(bindings, out obj))
			{
				if (!this.CreateObjectsAsNeeded(parent, objects, 1))
				{
					return 0;
				}
				objects[0].ShowGlyph(obj);
				return 1;
			}
			else
			{
				string text;
				if (!this.IsAllowed(ControllerElementGlyphBase.AllowedTypes.Text) || !ActionElementMap.TryGetCombinedElementIdentifierName(bindings, out text))
				{
					return 0;
				}
				if (!this.CreateObjectsAsNeeded(parent, objects, 1))
				{
					return 0;
				}
				objects[0].ShowText(text);
				return 1;
			}
		}

		protected override void Hide()
		{
			base.Hide();
			if (this._group1 != null && this._group1 != base.transform)
			{
				this._group1.gameObject.SetActive(false);
			}
			if (this._group2 != null && this._group2 != base.transform)
			{
				this._group2.gameObject.SetActive(false);
			}
		}

		protected virtual Transform GetObjectGroupTransform(int groupIndex)
		{
			if (groupIndex > 1)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (groupIndex != 0)
			{
				if (groupIndex != 1)
				{
					throw new NotImplementedException();
				}
				if (this._group1 == null)
				{
					return base.transform;
				}
				if (this._group2 != null)
				{
					return this._group2;
				}
				if (this._group1 != null)
				{
					return this._group1;
				}
				return base.transform;
			}
			else
			{
				if (!(this._group1 != null))
				{
					return base.transform;
				}
				return this._group1;
			}
		}

		protected virtual ControllerElementGlyphSelectorOptions GetOptionsOrDefault()
		{
			if (this._options != null && this._options.options == null)
			{
				Debug.LogError("Rewired: Options missing on " + typeof(ControllerElementGlyphSelectorOptions).Name + ". Global default options will be used instead.");
				return ControllerElementGlyphSelectorOptions.defaultOptions;
			}
			if (!(this._options != null))
			{
				return ControllerElementGlyphSelectorOptions.defaultOptions;
			}
			return this._options.options;
		}
	}
}
