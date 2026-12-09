using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;

namespace Rewired.Glyphs.UnityUI
{
	[AddComponentMenu("Rewired/Glyphs/Unity UI/Unity UI Text Mesh Pro Glyph Helper")]
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class UnityUITextMeshProGlyphHelper : MonoBehaviour
	{
		[SerializeField]
		[TextArea(3, 10)]
		[Tooltip("Enter text into this field and not in the TMPro Text field directly. Text will be parsed for special tags, and the final result will be passed on to the Text Mesh Pro Text component. See the documentation for special tag format.")]
		private string _text;

		[SerializeField]
		[Tooltip("Optional reference to an object that defines options. If blank, the global default options will be used.")]
		private ControllerElementGlyphSelectorOptionsSOBase _options;

		[SerializeField]
		[Tooltip("Options that control how Text Mesh Pro displays Sprites.")]
		private UnityUITextMeshProGlyphHelper.TMProSpriteOptions _spriteOptions = UnityUITextMeshProGlyphHelper.TMProSpriteOptions.Default;

		[SerializeField]
		[Tooltip("Optional material for Sprites. If blank, the default material will be used.\nMaterial is instantiated for each Sprite Asset, so making changes to values in the base material later will not affect Sprites. Changing the base material at runtime will copy only certain properties from the new material to Sprite materials.")]
		private Material _baseSpriteMaterial;

		[SerializeField]
		[Tooltip("If enabled, local values such as Sprite color will be used instead of the value on the base material.")]
		private bool _overrideSpriteMaterialProperties = true;

		[SerializeField]
		[Tooltip("These properties will override the properties on the Sprite material if Override Sprite Material Properties is enabled.")]
		private UnityUITextMeshProGlyphHelper.SpriteMaterialProperties _spriteMaterialProperties = UnityUITextMeshProGlyphHelper.SpriteMaterialProperties.Default;

		[NonSerialized]
		private TextMeshProUGUI _tmProText;

		[NonSerialized]
		private string _textPrev;

		[NonSerialized]
		private readonly StringBuilder _processTagSb = new StringBuilder();

		[NonSerialized]
		private readonly StringBuilder _tempSb = new StringBuilder();

		[NonSerialized]
		private readonly StringBuilder _tempSb2 = new StringBuilder();

		[NonSerialized]
		private UnityUITextMeshProGlyphHelper.Asset _primaryAsset;

		[NonSerialized]
		private readonly List<UnityUITextMeshProGlyphHelper.Asset> _assignedAssets = new List<UnityUITextMeshProGlyphHelper.Asset>();

		[NonSerialized]
		private readonly List<UnityUITextMeshProGlyphHelper.Asset> _assetsPool = new List<UnityUITextMeshProGlyphHelper.Asset>();

		[NonSerialized]
		private readonly List<ActionElementMap> _tempAems = new List<ActionElementMap>();

		[NonSerialized]
		private readonly List<Sprite> _tempGlyphs = new List<Sprite>();

		[NonSerialized]
		private readonly List<UnityUITextMeshProGlyphHelper.Asset> _dirtyAssets = new List<UnityUITextMeshProGlyphHelper.Asset>();

		[NonSerialized]
		private readonly List<string> _tempKeys = new List<string>();

		[NonSerialized]
		private readonly List<UnityUITextMeshProGlyphHelper.GlyphOrText> _glyphsOrTextTemp = new List<UnityUITextMeshProGlyphHelper.GlyphOrText>();

		[NonSerialized]
		private readonly List<UnityUITextMeshProGlyphHelper.Asset> _currentlyUsedAssets = new List<UnityUITextMeshProGlyphHelper.Asset>();

		[NonSerialized]
		private readonly List<UnityUITextMeshProGlyphHelper.Tag> _currentTags = new List<UnityUITextMeshProGlyphHelper.Tag>();

		[NonSerialized]
		private Dictionary<string, string> _tempStringDictionary = new Dictionary<string, string>();

		[NonSerialized]
		private bool _initialized;

		[NonSerialized]
		private bool _rebuildRequired;

		[NonSerialized]
		private Texture2D _stubTexture;

		private UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ControllerElementTag> __controllerElementTagPool;

		private UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ActionTag> __actionTagPool;

		private UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.PlayerTag> __playerTagPool;

		[NonSerialized]
		private Dictionary<string, UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler> __tagHandlers;

		private static string[] __s_displayTypeNames;

		private static UnityUITextMeshProGlyphHelper.DisplayType[] __s_displayTypeValues;

		private static string[] __s_axisRangeNames;

		private static AxisRange[] __s_axisRangeValues;

		private UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ControllerElementTag> controllerElementTagPool
		{
			get
			{
				if (this.__controllerElementTagPool == null)
				{
					return this.__controllerElementTagPool = new UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ControllerElementTag>();
				}
				return this.__controllerElementTagPool;
			}
		}

		private UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ActionTag> actionTagPool
		{
			get
			{
				if (this.__actionTagPool == null)
				{
					return this.__actionTagPool = new UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ActionTag>();
				}
				return this.__actionTagPool;
			}
		}

		private UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.PlayerTag> playerTagPool
		{
			get
			{
				if (this.__playerTagPool == null)
				{
					return this.__playerTagPool = new UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.PlayerTag>();
				}
				return this.__playerTagPool;
			}
		}

		private Dictionary<string, UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler> tagHandlers
		{
			get
			{
				if (this.__tagHandlers == null)
				{
					Dictionary<string, UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler> dictionary = new Dictionary<string, UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler>();
					dictionary.Add("rewiredelement", new UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler(this.ProcessTag_ControllerElement));
					dictionary.Add("rewiredaction", new UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler(this.ProcessTag_Action));
					dictionary.Add("rewiredplayer", new UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler(this.ProcessTag_Player));
					Dictionary<string, UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler> dictionary2 = dictionary;
					this.__tagHandlers = dictionary;
					return dictionary2;
				}
				return this.__tagHandlers;
			}
		}

		public virtual string text
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = value;
				this.RequireRebuild();
			}
		}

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

		public virtual UnityUITextMeshProGlyphHelper.TMProSpriteOptions spriteOptions
		{
			get
			{
				return this._spriteOptions;
			}
			set
			{
				this._spriteOptions = value;
				int count = this._assignedAssets.Count;
				for (int i = 0; i < count; i++)
				{
					int spriteCount = this._assignedAssets[i].spriteAsset.spriteCount;
					for (int j = 0; j < spriteCount; j++)
					{
						UnityUITextMeshProGlyphHelper.ITMProSprite sprite = this._assignedAssets[i].spriteAsset.GetSprite(j);
						if (sprite != null && !(sprite.sprite == null))
						{
							Rect rect = sprite.sprite.rect;
							sprite.xOffset = rect.width * this._spriteOptions.offsetSizeMultiplier.x + this._spriteOptions.extraOffset.x;
							sprite.yOffset = rect.height * this._spriteOptions.offsetSizeMultiplier.y + this._spriteOptions.extraOffset.y;
							sprite.xAdvance = rect.width * this._spriteOptions.xAdvanceWidthMultiplier + this._spriteOptions.extraXAdvance;
							sprite.scale = this._spriteOptions.scale;
						}
					}
					TMPro_EventManager.ON_SPRITE_ASSET_PROPERTY_CHANGED(true, this._assignedAssets[i].spriteAsset.GetSpriteAsset());
				}
			}
		}

		public virtual Material baseSpriteMaterial
		{
			get
			{
				return this._baseSpriteMaterial;
			}
			set
			{
				this._baseSpriteMaterial = value;
				Material sourceMaterial = ((this._baseSpriteMaterial != null) ? this._baseSpriteMaterial : this._primaryAsset.material);
				this.ForEachAsset(delegate(UnityUITextMeshProGlyphHelper.Asset asset)
				{
					UnityUITextMeshProGlyphHelper.CopyMaterialProperties(sourceMaterial, asset.material);
					if (this._overrideSpriteMaterialProperties)
					{
						UnityUITextMeshProGlyphHelper.CopySpriteMaterialPropertiesToMaterial(this._spriteMaterialProperties, asset.material);
					}
					TMPro_EventManager.ON_MATERIAL_PROPERTY_CHANGED(true, asset.material);
				});
			}
		}

		public virtual bool overrideSpriteMaterialProperties
		{
			get
			{
				return this._overrideSpriteMaterialProperties;
			}
			set
			{
				this._overrideSpriteMaterialProperties = value;
				if (value)
				{
					this.ForEachAsset(delegate(UnityUITextMeshProGlyphHelper.Asset asset)
					{
						UnityUITextMeshProGlyphHelper.CopySpriteMaterialPropertiesToMaterial(this._spriteMaterialProperties, asset.material);
						TMPro_EventManager.ON_MATERIAL_PROPERTY_CHANGED(true, asset.material);
					});
					return;
				}
				Material sourceMaterial = ((this._baseSpriteMaterial != null) ? this._baseSpriteMaterial : this._primaryAsset.material);
				this.ForEachAsset(delegate(UnityUITextMeshProGlyphHelper.Asset asset)
				{
					UnityUITextMeshProGlyphHelper.CopyMaterialProperties(sourceMaterial, asset.material);
					TMPro_EventManager.ON_MATERIAL_PROPERTY_CHANGED(true, asset.material);
				});
			}
		}

		public virtual UnityUITextMeshProGlyphHelper.SpriteMaterialProperties spriteMaterialProperties
		{
			get
			{
				return this._spriteMaterialProperties;
			}
			set
			{
				this._spriteMaterialProperties = value;
				if (!this._overrideSpriteMaterialProperties)
				{
					return;
				}
				this.ForEachAsset(delegate(UnityUITextMeshProGlyphHelper.Asset asset)
				{
					UnityUITextMeshProGlyphHelper.CopySpriteMaterialPropertiesToMaterial(this._spriteMaterialProperties, asset.material);
					TMPro_EventManager.ON_MATERIAL_PROPERTY_CHANGED(true, asset.material);
				});
			}
		}

		protected virtual void OnEnable()
		{
			this.Initialize();
		}

		protected virtual void Start()
		{
			this.MainUpdate();
		}

		protected virtual void Update()
		{
			if (!ReInput.isReady)
			{
				return;
			}
			this.MainUpdate();
		}

		protected virtual void OnDestroy()
		{
			if (this._primaryAsset != null)
			{
				if (this._tmProText != null && this._tmProText.spriteAsset == this._primaryAsset.spriteAsset.GetSpriteAsset())
				{
					this._tmProText.spriteAsset = null;
				}
				this._primaryAsset.Destroy();
				this._primaryAsset = null;
			}
			for (int i = 0; i < this._assignedAssets.Count; i++)
			{
				if (this._assignedAssets[i] != null)
				{
					this._assignedAssets[i].Destroy();
				}
			}
			this._assignedAssets.Clear();
			for (int j = 0; j < this._assetsPool.Count; j++)
			{
				if (this._assetsPool[j] != null)
				{
					this._assetsPool[j].Destroy();
				}
			}
			this._assetsPool.Clear();
			if (this._stubTexture != null)
			{
				Object.Destroy(this._stubTexture);
				this._stubTexture = null;
			}
			for (int k = 0; k < this._currentTags.Count; k++)
			{
				this._currentTags[k].ReturnToPool();
			}
		}

		public virtual void ForceUpdate()
		{
			if (!ReInput.isReady)
			{
				return;
			}
			this._rebuildRequired = true;
			this.Update();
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

		private bool Initialize()
		{
			if (this._initialized)
			{
				return true;
			}
			this._tmProText = base.GetComponent<TextMeshProUGUI>();
			this._stubTexture = new Texture2D(1, 1);
			this.CreatePrimaryAsset();
			this._initialized = true;
			return true;
		}

		private void MainUpdate()
		{
			bool flag = false;
			int count = this._currentTags.Count;
			for (int i = 0; i < count; i++)
			{
				UnityUITextMeshProGlyphHelper.Tag tag = this._currentTags[i];
				switch (tag.tagType)
				{
				case UnityUITextMeshProGlyphHelper.Tag.TagType.ControllerElement:
				{
					UnityUITextMeshProGlyphHelper.ControllerElementTag controllerElementTag = (UnityUITextMeshProGlyphHelper.ControllerElementTag)tag;
					this._glyphsOrTextTemp.Clear();
					this.TryGetControllerElementGlyphsOrText((UnityUITextMeshProGlyphHelper.ControllerElementTag)tag, this._glyphsOrTextTemp);
					if (!UnityUITextMeshProGlyphHelper.IsEqual(this._glyphsOrTextTemp, controllerElementTag.glyphsOrText))
					{
						flag = true;
					}
					break;
				}
				case UnityUITextMeshProGlyphHelper.Tag.TagType.Action:
				{
					UnityUITextMeshProGlyphHelper.ActionTag actionTag = (UnityUITextMeshProGlyphHelper.ActionTag)tag;
					string text;
					this.TryGetActionDisplayName(actionTag, out text);
					if (!string.Equals(actionTag.displayName, text, StringComparison.Ordinal))
					{
						flag = true;
					}
					break;
				}
				case UnityUITextMeshProGlyphHelper.Tag.TagType.Player:
				{
					UnityUITextMeshProGlyphHelper.PlayerTag playerTag = (UnityUITextMeshProGlyphHelper.PlayerTag)tag;
					string text2;
					this.TryGetPlayerDisplayName(playerTag, out text2);
					if (!string.Equals(playerTag.displayName, text2, StringComparison.Ordinal))
					{
						flag = true;
					}
					break;
				}
				default:
					throw new NotImplementedException();
				}
			}
			if (!string.Equals(this._text, this._textPrev, StringComparison.Ordinal))
			{
				this._textPrev = this._text;
				flag = true;
			}
			if (flag || this._rebuildRequired)
			{
				string text3;
				if (this.ParseText(this._textPrev, out text3))
				{
					this._tmProText.text = text3;
				}
				else
				{
					this._tmProText.text = this._text;
				}
			}
			int count2 = this._dirtyAssets.Count;
			if (count2 > 0)
			{
				for (int j = 0; j < count2; j++)
				{
					this._dirtyAssets[j].spriteAsset.UpdateLookupTables();
				}
				this._dirtyAssets.Clear();
			}
		}

		private bool ParseText(string text, out string newText)
		{
			newText = null;
			UnityUITextMeshProGlyphHelper.Tag.Clear(this._currentTags);
			this._currentlyUsedAssets.Clear();
			bool flag = false;
			while (this.ProcessNextTag(ref text, this._processTagSb))
			{
				flag = true;
				newText = text;
			}
			this.RemoveUnusedAssets();
			if (this._rebuildRequired)
			{
				this._rebuildRequired = false;
			}
			return flag;
		}

		private bool ProcessNextTag(ref string text, StringBuilder sb)
		{
			int num = 0;
			UnityUITextMeshProGlyphHelper.ParseTagAttributesHandler parseTagAttributesHandler = null;
			int num2 = -1;
			try
			{
				for (int i = 0; i < text.Length; i++)
				{
					char c = text[i];
					switch (num)
					{
					case 0:
						if (c == '<')
						{
							num2 = i;
							sb.Length = 0;
							num = 1;
						}
						break;
					case 1:
						if (UnityUITextMeshProGlyphHelper.IsValidTagNameChar(c))
						{
							sb.Append(char.ToLowerInvariant(c));
						}
						else if (char.IsWhiteSpace(c))
						{
							if (sb.Length > 0)
							{
								if (this.tagHandlers.TryGetValue(sb.ToString(), out parseTagAttributesHandler))
								{
									sb.Length = 0;
									num = 2;
								}
								else
								{
									num = 0;
									i--;
								}
							}
						}
						else
						{
							num = 0;
							i--;
						}
						break;
					case 2:
					{
						int num3 = text.IndexOf('>', i);
						if (num3 < 0)
						{
							throw new Exception("Malformed tag.");
						}
						string text2;
						if (parseTagAttributesHandler(text, i, num3 - i, out text2))
						{
							sb.Length = 0;
							if (num2 > 0)
							{
								sb.Append(text, 0, num2);
							}
							sb.Append(text2);
							int num4 = num3 + 1;
							if (num4 < text.Length)
							{
								sb.Append(text, num4, text.Length - num4);
							}
							text = sb.ToString();
							return true;
						}
						throw new Exception("Error parsing attributes.");
					}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
			}
			return false;
		}

		private bool ProcessTag_ControllerElement(string text, int startIndex, int count, out string replacement)
		{
			UnityUITextMeshProGlyphHelper.ControllerElementTag controllerElementTag;
			if (!UnityUITextMeshProGlyphHelper.ControllerElementTag.TryParseString(text, startIndex, count, this._tempSb, this._tempSb2, this._tempStringDictionary, this.controllerElementTagPool, out controllerElementTag))
			{
				replacement = null;
				return false;
			}
			this._currentTags.Add(controllerElementTag);
			controllerElementTag.glyphsOrText.Clear();
			if (!this.TryGetControllerElementGlyphsOrText(controllerElementTag, controllerElementTag.glyphsOrText))
			{
				replacement = null;
				return true;
			}
			this.TryCreateTMProString(controllerElementTag.glyphsOrText, out replacement);
			return true;
		}

		private bool ProcessTag_Action(string text, int startIndex, int count, out string replacement)
		{
			UnityUITextMeshProGlyphHelper.ActionTag actionTag;
			if (!UnityUITextMeshProGlyphHelper.ActionTag.TryParseString(text, startIndex, count, this._tempSb, this._tempSb2, this._tempStringDictionary, this.actionTagPool, out actionTag))
			{
				replacement = null;
				return false;
			}
			this._currentTags.Add(actionTag);
			this.TryGetActionDisplayName(actionTag, out replacement);
			return true;
		}

		private bool ProcessTag_Player(string text, int startIndex, int count, out string replacement)
		{
			UnityUITextMeshProGlyphHelper.PlayerTag playerTag;
			if (!UnityUITextMeshProGlyphHelper.PlayerTag.TryParseString(text, startIndex, count, this._tempSb, this._tempSb2, this._tempStringDictionary, this.playerTagPool, out playerTag))
			{
				replacement = null;
				return false;
			}
			this._currentTags.Add(playerTag);
			this.TryGetPlayerDisplayName(playerTag, out replacement);
			return true;
		}

		private bool TryCreateTMProString(List<UnityUITextMeshProGlyphHelper.GlyphOrText> glyphs, out string result)
		{
			StringBuilder tempSb = this._tempSb;
			tempSb.Length = 0;
			int count = glyphs.Count;
			for (int i = 0; i < count; i++)
			{
				string glyphKey = glyphs[i].glyphKey;
				if (glyphs[i].sprite != null && !string.IsNullOrEmpty(glyphKey) && this.TryAssignSprite(glyphs[i].sprite, glyphKey))
				{
					UnityUITextMeshProGlyphHelper.WriteSpriteKey(tempSb, glyphKey);
				}
				else
				{
					tempSb.Append(glyphs[i].name);
				}
				if (i < count - 1)
				{
					tempSb.Append(" ");
				}
			}
			result = tempSb.ToString();
			return !string.IsNullOrEmpty(result);
		}

		private bool TryGetControllerElementGlyphsOrText(UnityUITextMeshProGlyphHelper.ControllerElementTag tag, List<UnityUITextMeshProGlyphHelper.GlyphOrText> results)
		{
			if (tag == null)
			{
				return false;
			}
			this._tempAems.Clear();
			ActionElementMap actionElementMap;
			ActionElementMap actionElementMap2;
			if (!GlyphTools.TryGetActionElementMaps(tag.playerId, tag.actionId, tag.actionRange, this.GetOptionsOrDefault(), this._tempAems, out actionElementMap, out actionElementMap2))
			{
				return false;
			}
			if (actionElementMap != null && actionElementMap2 != null)
			{
				UnityUITextMeshProGlyphHelper.GlyphOrText glyphOrText = default(UnityUITextMeshProGlyphHelper.GlyphOrText);
				this._tempAems.Clear();
				this._tempAems.Add(actionElementMap);
				this._tempAems.Add(actionElementMap2);
				object obj;
				string text;
				if (UnityUITextMeshProGlyphHelper.IsGlyphAllowed(tag.type) && ActionElementMap.TryGetCombinedElementIdentifierGlyph(this._tempAems, out obj) && ActionElementMap.TryGetCombinedElementIdentifierFinalGlyphKey(this._tempAems, out text))
				{
					glyphOrText.glyphKey = text;
					glyphOrText.sprite = obj as Sprite;
					results.Add(glyphOrText);
					return true;
				}
				string text2;
				if (UnityUITextMeshProGlyphHelper.IsTextAllowed(tag.type) && ActionElementMap.TryGetCombinedElementIdentifierName(this._tempAems, out text2))
				{
					glyphOrText.name = text2;
					results.Add(glyphOrText);
					return true;
				}
			}
			bool flag = false;
			this._tempGlyphs.Clear();
			this._tempKeys.Clear();
			bool flag2 = flag | UnityUITextMeshProGlyphHelper.TryGetGlyphsOrText(actionElementMap, tag.type, this._tempGlyphs, this._tempKeys, results);
			this._tempGlyphs.Clear();
			this._tempKeys.Clear();
			return flag2 | UnityUITextMeshProGlyphHelper.TryGetGlyphsOrText(actionElementMap2, tag.type, this._tempGlyphs, this._tempKeys, results);
		}

		private bool TryGetActionDisplayName(UnityUITextMeshProGlyphHelper.ActionTag tag, out string result)
		{
			if (tag == null)
			{
				result = null;
				return false;
			}
			InputAction action = ReInput.mapping.GetAction(tag.actionId);
			if (action == null)
			{
				result = null;
				return false;
			}
			result = action.GetDisplayName(tag.actionRange);
			tag.displayName = result;
			return true;
		}

		private bool TryGetPlayerDisplayName(UnityUITextMeshProGlyphHelper.PlayerTag tag, out string result)
		{
			if (tag == null)
			{
				result = null;
				return false;
			}
			Player player = ReInput.players.GetPlayer(tag.playerId);
			if (player == null)
			{
				result = null;
				return false;
			}
			result = player.descriptiveName;
			tag.displayName = result;
			return true;
		}

		private bool TryAssignSprite(Sprite sprite, string key)
		{
			UnityUITextMeshProGlyphHelper.Asset orCreateAsset = this.GetOrCreateAsset(sprite);
			if (orCreateAsset == null)
			{
				return false;
			}
			UnityUITextMeshProGlyphHelper.ITMProSpriteAsset spriteAsset = orCreateAsset.spriteAsset;
			if (!spriteAsset.Contains(key))
			{
				Rect rect = sprite.rect;
				UnityUITextMeshProGlyphHelper.ITMProSprite itmproSprite = UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper.CreateSprite();
				itmproSprite.width = rect.width;
				itmproSprite.height = rect.height;
				itmproSprite.position = new Vector2(rect.x, rect.y);
				itmproSprite.xOffset = rect.width * this._spriteOptions.offsetSizeMultiplier.x + this._spriteOptions.extraOffset.x;
				itmproSprite.yOffset = rect.height * this._spriteOptions.offsetSizeMultiplier.y + this._spriteOptions.extraOffset.y;
				itmproSprite.xAdvance = rect.width * this._spriteOptions.xAdvanceWidthMultiplier + this._spriteOptions.extraXAdvance;
				itmproSprite.scale = this._spriteOptions.scale;
				itmproSprite.pivot = new Vector2(rect.width * -0.5f, rect.height * 0.5f);
				itmproSprite.name = key;
				itmproSprite.hashCode = TMP_TextUtilities.GetSimpleHashCode(key);
				itmproSprite.sprite = sprite;
				spriteAsset.AddSprite(itmproSprite);
				this.SetDirty(orCreateAsset);
			}
			if (!this._currentlyUsedAssets.Contains(orCreateAsset))
			{
				this._currentlyUsedAssets.Add(orCreateAsset);
			}
			return true;
		}

		private void RequireRebuild()
		{
			this._rebuildRequired = true;
		}

		private void CreatePrimaryAsset()
		{
			if (this._primaryAsset != null)
			{
				return;
			}
			this._primaryAsset = new UnityUITextMeshProGlyphHelper.Asset(null);
			this._tmProText.spriteAsset = this._primaryAsset.spriteAsset.GetSpriteAsset();
		}

		private UnityUITextMeshProGlyphHelper.Asset GetOrCreateAsset(Sprite sprite)
		{
			if (sprite == null || sprite.texture == null)
			{
				return null;
			}
			int count = this._assignedAssets.Count;
			for (int i = 0; i < count; i++)
			{
				if (this._assignedAssets[i] != null && this._assignedAssets[i].spriteAsset.spriteSheet == sprite.texture)
				{
					return this._assignedAssets[i];
				}
			}
			UnityUITextMeshProGlyphHelper.Asset asset = null;
			int count2 = this._assetsPool.Count;
			for (int j = 0; j < count2; j++)
			{
				if (this._assetsPool[j] != null)
				{
					asset = this._assetsPool[j];
					this._assetsPool.RemoveAt(j);
					break;
				}
			}
			if (asset == null)
			{
				asset = this.CreateAsset();
			}
			asset.spriteAsset.spriteSheet = sprite.texture;
			asset.material.SetTexture(ShaderUtilities.ID_MainTex, sprite.texture);
			List<TMP_SpriteAsset> list = this._primaryAsset.spriteAsset.GetSpriteAsset().fallbackSpriteAssets;
			if (list == null)
			{
				list = new List<TMP_SpriteAsset>();
				this._primaryAsset.spriteAsset.GetSpriteAsset().fallbackSpriteAssets = list;
			}
			list.Add(asset.spriteAsset.GetSpriteAsset());
			this._assignedAssets.Add(asset);
			return asset;
		}

		private UnityUITextMeshProGlyphHelper.Asset CreateAsset()
		{
			UnityUITextMeshProGlyphHelper.Asset asset = new UnityUITextMeshProGlyphHelper.Asset(this._baseSpriteMaterial);
			if (this._overrideSpriteMaterialProperties)
			{
				UnityUITextMeshProGlyphHelper.CopySpriteMaterialPropertiesToMaterial(this._spriteMaterialProperties, asset.material);
			}
			return asset;
		}

		private void RemoveUnusedAssets()
		{
			int num = 0;
			for (int i = this._assignedAssets.Count - 1; i >= 0; i--)
			{
				UnityUITextMeshProGlyphHelper.Asset asset = this._assignedAssets[i];
				if (asset != null && !this._currentlyUsedAssets.Contains(asset))
				{
					if (num >= 2)
					{
						this._primaryAsset.spriteAsset.GetSpriteAsset().fallbackSpriteAssets.Remove(asset.spriteAsset.GetSpriteAsset());
						asset.spriteAsset.spriteSheet = null;
						asset.spriteAsset.Clear();
						asset.material.SetTexture(ShaderUtilities.ID_MainTex, this._stubTexture);
						this._assetsPool.Add(asset);
						this._assignedAssets.RemoveAt(i);
					}
					else
					{
						num++;
					}
				}
			}
		}

		private void SetDirty(UnityUITextMeshProGlyphHelper.Asset asset)
		{
			if (this._dirtyAssets.Contains(asset))
			{
				return;
			}
			this._dirtyAssets.Add(asset);
		}

		private void ForEachAsset(Action<UnityUITextMeshProGlyphHelper.Asset> callback)
		{
			if (callback == null)
			{
				return;
			}
			int num = this._assignedAssets.Count;
			for (int i = 0; i < num; i++)
			{
				if (this._assignedAssets[i] != null)
				{
					callback(this._assignedAssets[i]);
				}
			}
			num = this._assetsPool.Count;
			for (int j = 0; j < num; j++)
			{
				if (this._assetsPool[j] != null)
				{
					callback(this._assetsPool[j]);
				}
			}
		}

		private static int shaderPropertyId_color
		{
			get
			{
				return Shader.PropertyToID("_Color");
			}
		}

		private static string[] s_displayTypeNames
		{
			get
			{
				if (UnityUITextMeshProGlyphHelper.__s_displayTypeNames == null)
				{
					return UnityUITextMeshProGlyphHelper.__s_displayTypeNames = Enum.GetNames(typeof(UnityUITextMeshProGlyphHelper.DisplayType));
				}
				return UnityUITextMeshProGlyphHelper.__s_displayTypeNames;
			}
		}

		private static UnityUITextMeshProGlyphHelper.DisplayType[] s_displayTypeValues
		{
			get
			{
				if (UnityUITextMeshProGlyphHelper.__s_displayTypeValues == null)
				{
					return UnityUITextMeshProGlyphHelper.__s_displayTypeValues = (UnityUITextMeshProGlyphHelper.DisplayType[])Enum.GetValues(typeof(UnityUITextMeshProGlyphHelper.DisplayType));
				}
				return UnityUITextMeshProGlyphHelper.__s_displayTypeValues;
			}
		}

		private static string[] s_axisRangeNames
		{
			get
			{
				if (UnityUITextMeshProGlyphHelper.__s_axisRangeNames == null)
				{
					return UnityUITextMeshProGlyphHelper.__s_axisRangeNames = Enum.GetNames(typeof(AxisRange));
				}
				return UnityUITextMeshProGlyphHelper.__s_axisRangeNames;
			}
		}

		private static AxisRange[] s_axisRangeValues
		{
			get
			{
				if (UnityUITextMeshProGlyphHelper.__s_axisRangeValues == null)
				{
					return UnityUITextMeshProGlyphHelper.__s_axisRangeValues = (AxisRange[])Enum.GetValues(typeof(AxisRange));
				}
				return UnityUITextMeshProGlyphHelper.__s_axisRangeValues;
			}
		}

		private static void ParseAttributes(string text, int startIndex, int count, StringBuilder sbKey, StringBuilder sbValue, Dictionary<string, string> results)
		{
			if (string.IsNullOrEmpty(text) || startIndex < 0 || startIndex >= text.Length)
			{
				return;
			}
			results.Clear();
			sbKey.Length = 0;
			sbValue.Length = 0;
			bool flag = true;
			int num = startIndex + count - 1;
			int num2 = 0;
			try
			{
				for (int i = startIndex; i < startIndex + count; i++)
				{
					char c = text[i];
					switch (num2)
					{
					case 0:
						if (UnityUITextMeshProGlyphHelper.IsValidKeyChar(c))
						{
							num2 = 1;
							i--;
							sbKey.Length = 0;
						}
						break;
					case 1:
						if (c == '=')
						{
							if (sbKey.Length == 0)
							{
								throw new Exception("Key was blank.");
							}
							num2 = 2;
						}
						else if (UnityUITextMeshProGlyphHelper.IsValidKeyChar(c))
						{
							sbKey.Append(char.ToLowerInvariant(c));
						}
						else if (!char.IsWhiteSpace(c))
						{
							throw new Exception("Error parsing key.");
						}
						break;
					case 2:
						if ((flag = c == '"') || UnityUITextMeshProGlyphHelper.IsValidNonQuotedValueChar(c))
						{
							if (!flag)
							{
								i--;
							}
							sbValue.Length = 0;
							num2 = 3;
						}
						break;
					case 3:
						if ((flag && c == '"') || (!flag && (i == num || char.IsWhiteSpace(c))))
						{
							if (!flag && i == num)
							{
								sbValue.Append(c);
							}
							if (sbValue.Length == 0)
							{
								throw new Exception("Value was blank.");
							}
							if (results == null)
							{
								results = new Dictionary<string, string>();
							}
							results.Add(sbKey.ToString(), sbValue.ToString());
							num2 = 0;
						}
						else
						{
							sbValue.Append(c);
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
			}
		}

		private static bool IsValidKeyChar(char c)
		{
			return char.IsLetterOrDigit(c) || c == '_';
		}

		private static bool IsValidTagNameChar(char c)
		{
			return char.IsLetterOrDigit(c) || c == '_';
		}

		private static bool IsValidNonQuotedValueChar(char c)
		{
			return char.IsDigit(c);
		}

		private static bool IsEqual(List<UnityUITextMeshProGlyphHelper.GlyphOrText> a, List<UnityUITextMeshProGlyphHelper.GlyphOrText> b)
		{
			if (a.Count != b.Count)
			{
				return false;
			}
			for (int i = 0; i < a.Count; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		private static void WriteSpriteKey(StringBuilder sb, string key)
		{
			sb.Append("<sprite name=\"");
			sb.Append(key);
			sb.Append("\">");
		}

		private static bool TryGetGlyphsOrText(ActionElementMap aem, UnityUITextMeshProGlyphHelper.DisplayType displayType, List<Sprite> glyphs, List<string> keys, List<UnityUITextMeshProGlyphHelper.GlyphOrText> results)
		{
			if (aem == null || glyphs == null || results == null)
			{
				return false;
			}
			if (UnityUITextMeshProGlyphHelper.IsGlyphAllowed(displayType) && aem.GetElementIdentifierGlyphs<Sprite>(glyphs) > 0)
			{
				aem.GetElementIdentifierFinalGlyphKeys(keys);
				if (keys.Count != glyphs.Count)
				{
					Debug.LogError("Rewired: Glyph key count does not match glyph count.");
				}
				else
				{
					int count = glyphs.Count;
					for (int i = 0; i < count; i++)
					{
						results.Add(new UnityUITextMeshProGlyphHelper.GlyphOrText
						{
							glyphKey = keys[i],
							sprite = glyphs[i]
						});
					}
					if (count > 0)
					{
						return true;
					}
				}
			}
			if (UnityUITextMeshProGlyphHelper.IsTextAllowed(displayType))
			{
				results.Add(new UnityUITextMeshProGlyphHelper.GlyphOrText
				{
					name = aem.elementIdentifierName
				});
				return true;
			}
			return false;
		}

		private static bool IsGlyphAllowed(UnityUITextMeshProGlyphHelper.DisplayType displayType)
		{
			return displayType == UnityUITextMeshProGlyphHelper.DisplayType.Glyph || displayType == UnityUITextMeshProGlyphHelper.DisplayType.GlyphOrText;
		}

		private static bool IsTextAllowed(UnityUITextMeshProGlyphHelper.DisplayType displayType)
		{
			return displayType == UnityUITextMeshProGlyphHelper.DisplayType.Text || displayType == UnityUITextMeshProGlyphHelper.DisplayType.GlyphOrText;
		}

		private static void CopyMaterialProperties(Material source, Material destination)
		{
			if (source == null || destination == null)
			{
				return;
			}
			destination.shader = source.shader;
			if (source.shaderKeywords != null)
			{
				string[] array = new string[source.shaderKeywords.Length];
				Array.Copy(source.shaderKeywords, array, source.shaderKeywords.Length);
				destination.shaderKeywords = array;
			}
			else
			{
				destination.shaderKeywords = null;
			}
			if (source.HasProperty(UnityUITextMeshProGlyphHelper.shaderPropertyId_color) && destination.HasProperty(UnityUITextMeshProGlyphHelper.shaderPropertyId_color))
			{
				destination.color = source.color;
			}
			destination.renderQueue = source.renderQueue;
			destination.globalIlluminationFlags = source.globalIlluminationFlags;
		}

		private static void CopySpriteMaterialPropertiesToMaterial(UnityUITextMeshProGlyphHelper.SpriteMaterialProperties properties, Material material)
		{
			if (material == null)
			{
				return;
			}
			if (material.HasProperty(UnityUITextMeshProGlyphHelper.shaderPropertyId_color))
			{
				material.color = properties.color;
			}
		}

		private delegate bool ParseTagAttributesHandler(string text, int startIndex, int count, out string replacement);

		private abstract class Tag
		{
			public readonly UnityUITextMeshProGlyphHelper.Tag.TagType tagType;

			private UnityUITextMeshProGlyphHelper.Tag.Pool _pool;

			protected Tag(UnityUITextMeshProGlyphHelper.Tag.TagType tagType)
			{
				this.tagType = tagType;
			}

			protected UnityUITextMeshProGlyphHelper.Tag.Pool pool
			{
				get
				{
					return this._pool;
				}
				set
				{
					this._pool = value;
				}
			}

			public void ReturnToPool()
			{
				if (this._pool == null)
				{
					return;
				}
				this._pool.Return(this);
			}

			protected abstract void Clear();

			public static void Clear(List<UnityUITextMeshProGlyphHelper.Tag> list)
			{
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					if (list[i] != null)
					{
						list[i].ReturnToPool();
					}
				}
				list.Clear();
			}

			public enum TagType
			{
				ControllerElement,
				Action,
				Player
			}

			public abstract class Pool
			{
				public abstract bool Return(UnityUITextMeshProGlyphHelper.Tag obj);
			}

			public sealed class Pool<T> : UnityUITextMeshProGlyphHelper.Tag.Pool where T : UnityUITextMeshProGlyphHelper.Tag, new()
			{
				private readonly List<T> _list;

				public Pool()
				{
					this._list = new List<T>();
				}

				public T Get()
				{
					T t;
					if (this._list.Count == 0)
					{
						t = new T();
						if (t != null)
						{
							t.pool = this;
						}
						return t;
					}
					int num = this._list.Count - 1;
					t = this._list[num];
					this._list.RemoveAt(num);
					return t;
				}

				public override bool Return(UnityUITextMeshProGlyphHelper.Tag obj)
				{
					T t = obj as T;
					if (t == null || t.pool != this)
					{
						return false;
					}
					t.Clear();
					if (this._list.Contains(t))
					{
						return false;
					}
					this._list.Add(t);
					return true;
				}
			}
		}

		private sealed class ControllerElementTag : UnityUITextMeshProGlyphHelper.Tag
		{
			public UnityUITextMeshProGlyphHelper.DisplayType type;

			public int playerId;

			public int actionId;

			public AxisRange actionRange;

			private readonly List<UnityUITextMeshProGlyphHelper.GlyphOrText> _glyphsOrText;

			public List<UnityUITextMeshProGlyphHelper.GlyphOrText> glyphsOrText
			{
				get
				{
					return this._glyphsOrText;
				}
			}

			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(typeof(UnityUITextMeshProGlyphHelper.ControllerElementTag).Name);
				stringBuilder.Append(": ");
				stringBuilder.Append("type = ");
				stringBuilder.Append(this.type);
				stringBuilder.Append(", playerId = ");
				stringBuilder.Append(this.playerId);
				stringBuilder.Append(", actionId = ");
				stringBuilder.Append(this.actionId);
				stringBuilder.Append(", actionRange = ");
				stringBuilder.Append(this.actionRange);
				return stringBuilder.ToString();
			}

			public ControllerElementTag()
				: base(UnityUITextMeshProGlyphHelper.Tag.TagType.ControllerElement)
			{
				this._glyphsOrText = new List<UnityUITextMeshProGlyphHelper.GlyphOrText>();
				this.Clear();
			}

			protected override void Clear()
			{
				this.type = UnityUITextMeshProGlyphHelper.DisplayType.GlyphOrText;
				this.playerId = -1;
				this.actionId = -1;
				this.actionRange = AxisRange.Full;
				this._glyphsOrText.Clear();
			}

			public static bool TryParseString(string text, int startIndex, int count, StringBuilder sb1, StringBuilder sb2, Dictionary<string, string> workDictionary, UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ControllerElementTag> pool, out UnityUITextMeshProGlyphHelper.ControllerElementTag result)
			{
				result = null;
				if (string.IsNullOrEmpty(text) || startIndex < 0 || startIndex + count >= text.Length)
				{
					return false;
				}
				UnityUITextMeshProGlyphHelper.ParseAttributes(text, startIndex, count, sb1, sb2, workDictionary);
				if (workDictionary.Count == 0)
				{
					return false;
				}
				result = pool.Get();
				bool flag3;
				try
				{
					string text2;
					if (workDictionary.TryGetValue("type", out text2))
					{
						bool flag = false;
						for (int i = 0; i < UnityUITextMeshProGlyphHelper.s_displayTypeNames.Length; i++)
						{
							if (string.Equals(text2, UnityUITextMeshProGlyphHelper.s_displayTypeNames[i], StringComparison.OrdinalIgnoreCase))
							{
								result.type = UnityUITextMeshProGlyphHelper.s_displayTypeValues[i];
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							throw new Exception("Invalid type: " + text2);
						}
					}
					else
					{
						result.type = UnityUITextMeshProGlyphHelper.DisplayType.GlyphOrText;
					}
					if (workDictionary.TryGetValue("playerid", out text2))
					{
						result.playerId = int.Parse(text2);
						if (ReInput.players.GetPlayer(result.playerId) == null)
						{
							throw new Exception("Invalid Player Id: " + result.playerId.ToString());
						}
					}
					else
					{
						if (!workDictionary.TryGetValue("playername", out text2))
						{
							throw new Exception("Player name/id missing.");
						}
						Player player = ReInput.players.GetPlayer(text2);
						if (player == null)
						{
							throw new Exception("Invalid Player name: " + text2);
						}
						result.playerId = player.id;
					}
					if (workDictionary.TryGetValue("actionid", out text2))
					{
						result.actionId = int.Parse(text2);
						if (ReInput.mapping.GetAction(result.actionId) == null)
						{
							throw new Exception("Invalid Action Id: " + result.actionId.ToString());
						}
					}
					else
					{
						if (!workDictionary.TryGetValue("actionname", out text2))
						{
							throw new Exception("Action name/id missing.");
						}
						InputAction action = ReInput.mapping.GetAction(text2);
						if (action == null)
						{
							throw new Exception("Invalid Action name: " + text2);
						}
						result.actionId = action.id;
					}
					if (workDictionary.TryGetValue("actionrange", out text2))
					{
						bool flag2 = false;
						for (int j = 0; j < UnityUITextMeshProGlyphHelper.s_axisRangeNames.Length; j++)
						{
							if (string.Equals(text2, UnityUITextMeshProGlyphHelper.s_axisRangeNames[j], StringComparison.OrdinalIgnoreCase))
							{
								result.actionRange = UnityUITextMeshProGlyphHelper.s_axisRangeValues[j];
								flag2 = true;
								break;
							}
						}
						if (!flag2)
						{
							throw new Exception("Invalid Action Range: " + text2);
						}
					}
					else
					{
						result.actionRange = AxisRange.Full;
					}
					flag3 = true;
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
					result.ReturnToPool();
					flag3 = false;
				}
				return flag3;
			}
		}

		private sealed class ActionTag : UnityUITextMeshProGlyphHelper.Tag
		{
			public int actionId;

			public AxisRange actionRange;

			private string _displayName;

			public string displayName
			{
				get
				{
					return this._displayName;
				}
				set
				{
					this._displayName = value;
				}
			}

			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(typeof(UnityUITextMeshProGlyphHelper.ControllerElementTag).Name);
				stringBuilder.Append(": ");
				stringBuilder.Append("actionId = ");
				stringBuilder.Append(this.actionId);
				stringBuilder.Append(", actionRange = ");
				stringBuilder.Append(this.actionRange);
				return stringBuilder.ToString();
			}

			public ActionTag()
				: base(UnityUITextMeshProGlyphHelper.Tag.TagType.Action)
			{
				this.Clear();
			}

			protected override void Clear()
			{
				this.actionId = -1;
				this.actionRange = AxisRange.Full;
				this._displayName = null;
			}

			public static bool TryParseString(string text, int startIndex, int count, StringBuilder sb1, StringBuilder sb2, Dictionary<string, string> workDictionary, UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.ActionTag> pool, out UnityUITextMeshProGlyphHelper.ActionTag result)
			{
				result = null;
				if (string.IsNullOrEmpty(text) || startIndex < 0 || startIndex + count >= text.Length)
				{
					return false;
				}
				UnityUITextMeshProGlyphHelper.ParseAttributes(text, startIndex, count, sb1, sb2, workDictionary);
				if (workDictionary.Count == 0)
				{
					return false;
				}
				result = pool.Get();
				bool flag2;
				try
				{
					string text2;
					if (workDictionary.TryGetValue("id", out text2) || workDictionary.TryGetValue("actionid", out text2))
					{
						result.actionId = int.Parse(text2);
						if (ReInput.mapping.GetAction(result.actionId) == null)
						{
							throw new Exception("Invalid Action Id: " + result.actionId.ToString());
						}
					}
					else
					{
						if (!workDictionary.TryGetValue("name", out text2) && !workDictionary.TryGetValue("actionname", out text2))
						{
							throw new Exception("Action name/id missing.");
						}
						InputAction action = ReInput.mapping.GetAction(text2);
						if (action == null)
						{
							throw new Exception("Invalid Action name: " + text2);
						}
						result.actionId = action.id;
					}
					if (workDictionary.TryGetValue("range", out text2) || workDictionary.TryGetValue("actionrange", out text2))
					{
						bool flag = false;
						for (int i = 0; i < UnityUITextMeshProGlyphHelper.s_axisRangeNames.Length; i++)
						{
							if (string.Equals(text2, UnityUITextMeshProGlyphHelper.s_axisRangeNames[i], StringComparison.OrdinalIgnoreCase))
							{
								result.actionRange = UnityUITextMeshProGlyphHelper.s_axisRangeValues[i];
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							throw new Exception("Invalid Action Range: " + text2);
						}
					}
					else
					{
						result.actionRange = AxisRange.Full;
					}
					flag2 = true;
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
					result.ReturnToPool();
					flag2 = false;
				}
				return flag2;
			}
		}

		private sealed class PlayerTag : UnityUITextMeshProGlyphHelper.Tag
		{
			public int playerId;

			private string _displayName;

			public string displayName
			{
				get
				{
					return this._displayName;
				}
				set
				{
					this._displayName = value;
				}
			}

			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(typeof(UnityUITextMeshProGlyphHelper.ControllerElementTag).Name);
				stringBuilder.Append(": ");
				stringBuilder.Append("playerId = ");
				stringBuilder.Append(this.playerId);
				return stringBuilder.ToString();
			}

			public PlayerTag()
				: base(UnityUITextMeshProGlyphHelper.Tag.TagType.Player)
			{
				this.Clear();
			}

			protected override void Clear()
			{
				this.playerId = -1;
				this._displayName = null;
			}

			public static bool TryParseString(string text, int startIndex, int count, StringBuilder sb1, StringBuilder sb2, Dictionary<string, string> workDictionary, UnityUITextMeshProGlyphHelper.Tag.Pool<UnityUITextMeshProGlyphHelper.PlayerTag> pool, out UnityUITextMeshProGlyphHelper.PlayerTag result)
			{
				result = null;
				if (string.IsNullOrEmpty(text) || startIndex < 0 || startIndex + count >= text.Length)
				{
					return false;
				}
				UnityUITextMeshProGlyphHelper.ParseAttributes(text, startIndex, count, sb1, sb2, workDictionary);
				if (workDictionary.Count == 0)
				{
					return false;
				}
				result = pool.Get();
				bool flag;
				try
				{
					string text2;
					if (workDictionary.TryGetValue("id", out text2) || workDictionary.TryGetValue("playerid", out text2))
					{
						result.playerId = int.Parse(text2);
						if (ReInput.players.GetPlayer(result.playerId) == null)
						{
							throw new Exception("Invalid Player Id: " + result.playerId.ToString());
						}
					}
					else
					{
						if (!workDictionary.TryGetValue("name", out text2) && !workDictionary.TryGetValue("playername", out text2))
						{
							throw new Exception("Player name/id missing.");
						}
						Player player = ReInput.players.GetPlayer(text2);
						if (player == null)
						{
							throw new Exception("Invalid Player name: " + text2);
						}
						result.playerId = player.id;
					}
					flag = true;
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
					result.ReturnToPool();
					flag = false;
				}
				return flag;
			}
		}

		private struct GlyphOrText : IEquatable<UnityUITextMeshProGlyphHelper.GlyphOrText>
		{
			public string glyphKey;

			public Sprite sprite;

			public string name;

			public override bool Equals(object obj)
			{
				if (!(obj is UnityUITextMeshProGlyphHelper.GlyphOrText))
				{
					return false;
				}
				UnityUITextMeshProGlyphHelper.GlyphOrText glyphOrText = (UnityUITextMeshProGlyphHelper.GlyphOrText)obj;
				return string.Equals(glyphOrText.glyphKey, this.glyphKey, StringComparison.Ordinal) && glyphOrText.sprite == this.sprite && string.Equals(glyphOrText.name, this.name, StringComparison.Ordinal);
			}

			public override int GetHashCode()
			{
				return ((17 * 29 + this.glyphKey.GetHashCode()) * 29 + this.sprite.GetHashCode()) * 29 + this.name.GetHashCode();
			}

			public bool Equals(UnityUITextMeshProGlyphHelper.GlyphOrText other)
			{
				return string.Equals(other.glyphKey, this.glyphKey, StringComparison.Ordinal) && other.sprite == this.sprite && string.Equals(other.name, this.name, StringComparison.Ordinal);
			}

			public static bool operator ==(UnityUITextMeshProGlyphHelper.GlyphOrText a, UnityUITextMeshProGlyphHelper.GlyphOrText b)
			{
				return string.Equals(a.glyphKey, b.glyphKey, StringComparison.Ordinal) && a.sprite == b.sprite && string.Equals(a.name, b.name, StringComparison.Ordinal);
			}

			public static bool operator !=(UnityUITextMeshProGlyphHelper.GlyphOrText a, UnityUITextMeshProGlyphHelper.GlyphOrText b)
			{
				return !(a == b);
			}
		}

		private class Asset
		{
			public readonly uint id;

			private UnityUITextMeshProGlyphHelper.ITMProSpriteAsset _spriteAsset;

			private Material _material;

			private static uint s_idCounter;

			private static Shader __tmProShader;

			public UnityUITextMeshProGlyphHelper.ITMProSpriteAsset spriteAsset
			{
				get
				{
					return this._spriteAsset;
				}
			}

			public Material material
			{
				get
				{
					return this._material;
				}
			}

			public Asset(Material baseMaterial)
			{
				this.id = UnityUITextMeshProGlyphHelper.Asset.s_idCounter++;
				this._spriteAsset = UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper.CreateSpriteAsset();
				TMP_SpriteAsset spriteAsset = this._spriteAsset.GetSpriteAsset();
				spriteAsset.name = typeof(UnityUITextMeshProGlyphHelper).Name + " SpriteAsset " + this.id.ToString();
				spriteAsset.hashCode = TMP_TextUtilities.GetSimpleHashCode(spriteAsset.name);
				this._material = UnityUITextMeshProGlyphHelper.Asset.CreateMaterial(baseMaterial, this.id);
				if (this._spriteAsset != null)
				{
					spriteAsset.material = this.material;
					spriteAsset.materialHashCode = TMP_TextUtilities.GetSimpleHashCode(this.material.name);
				}
			}

			public static Material CreateMaterial(Material baseMaterial, uint id)
			{
				Material material = ((baseMaterial != null) ? new Material(baseMaterial) : new Material(UnityUITextMeshProGlyphHelper.Asset.tmProShader));
				material.name = typeof(UnityUITextMeshProGlyphHelper).Name + " Material " + id.ToString();
				material.hideFlags = HideFlags.HideInHierarchy;
				return material;
			}

			public void Destroy()
			{
				if (this._spriteAsset != null)
				{
					this._spriteAsset.Destroy();
					this._spriteAsset = null;
				}
				if (this._material != null)
				{
					Object.Destroy(this._material);
					this._material = null;
				}
			}

			private static Shader tmProShader
			{
				get
				{
					if (UnityUITextMeshProGlyphHelper.Asset.__tmProShader == null)
					{
						ShaderUtilities.GetShaderPropertyIDs();
						UnityUITextMeshProGlyphHelper.Asset.__tmProShader = Shader.Find("TextMeshPro/Sprite");
					}
					return UnityUITextMeshProGlyphHelper.Asset.__tmProShader;
				}
			}
		}

		[Serializable]
		public struct TMProSpriteOptions : IEquatable<UnityUITextMeshProGlyphHelper.TMProSpriteOptions>
		{
			[SerializeField]
			[Tooltip("Scale.")]
			private float _scale;

			[SerializeField]
			[Tooltip("This value will be multiplied by the Sprite width and height and applied to offset.")]
			private Vector2 _offsetSizeMultiplier;

			[SerializeField]
			[Tooltip("An extra offset that is cumulative with Offset Size Multiplier.")]
			private Vector2 _extraOffset;

			[SerializeField]
			[Tooltip("This value will be multiplied by the Sprite width applied to X Advance.")]
			private float _xAdvanceWidthMultiplier;

			[SerializeField]
			[Tooltip("An extra offset that is cumulative with X Advance Width Multiplier.")]
			private float _extraXAdvance;

			public float scale
			{
				get
				{
					return this._scale;
				}
				set
				{
					this._scale = value;
				}
			}

			public Vector2 offsetSizeMultiplier
			{
				get
				{
					return this._offsetSizeMultiplier;
				}
				set
				{
					this._offsetSizeMultiplier = value;
				}
			}

			public Vector2 extraOffset
			{
				get
				{
					return this._extraOffset;
				}
				set
				{
					this._extraOffset = value;
				}
			}

			public float xAdvanceWidthMultiplier
			{
				get
				{
					return this._xAdvanceWidthMultiplier;
				}
				set
				{
					this._xAdvanceWidthMultiplier = value;
				}
			}

			public float extraXAdvance
			{
				get
				{
					return this._extraXAdvance;
				}
				set
				{
					this._extraXAdvance = value;
				}
			}

			public static UnityUITextMeshProGlyphHelper.TMProSpriteOptions Default
			{
				get
				{
					return new UnityUITextMeshProGlyphHelper.TMProSpriteOptions
					{
						scale = 1.5f,
						extraOffset = default(Vector2),
						offsetSizeMultiplier = new Vector2(0f, 0.75f),
						xAdvanceWidthMultiplier = 1f
					};
				}
			}

			public override bool Equals(object obj)
			{
				if (!(obj is UnityUITextMeshProGlyphHelper.TMProSpriteOptions))
				{
					return false;
				}
				UnityUITextMeshProGlyphHelper.TMProSpriteOptions tmproSpriteOptions = (UnityUITextMeshProGlyphHelper.TMProSpriteOptions)obj;
				return tmproSpriteOptions._scale == this._scale && tmproSpriteOptions._offsetSizeMultiplier == this._offsetSizeMultiplier && tmproSpriteOptions._extraOffset == this._extraOffset && tmproSpriteOptions._xAdvanceWidthMultiplier == this._xAdvanceWidthMultiplier && tmproSpriteOptions._extraXAdvance == this._extraXAdvance;
			}

			public override int GetHashCode()
			{
				return ((((17 * 29 + this._scale.GetHashCode()) * 29 + this._offsetSizeMultiplier.GetHashCode()) * 29 + this._extraOffset.GetHashCode()) * 29 + this._xAdvanceWidthMultiplier.GetHashCode()) * 29 + this._extraXAdvance.GetHashCode();
			}

			public bool Equals(UnityUITextMeshProGlyphHelper.TMProSpriteOptions other)
			{
				return other._scale == this._scale && other._offsetSizeMultiplier == this._offsetSizeMultiplier && other._extraOffset == this._extraOffset && other._xAdvanceWidthMultiplier == this._xAdvanceWidthMultiplier && other._extraXAdvance == this._extraXAdvance;
			}

			public static bool operator ==(UnityUITextMeshProGlyphHelper.TMProSpriteOptions a, UnityUITextMeshProGlyphHelper.TMProSpriteOptions b)
			{
				return a._scale == b._scale && a._offsetSizeMultiplier == b._offsetSizeMultiplier && a._extraOffset == b._extraOffset && a._xAdvanceWidthMultiplier == b._xAdvanceWidthMultiplier && a._extraXAdvance == b._extraXAdvance;
			}

			public static bool operator !=(UnityUITextMeshProGlyphHelper.TMProSpriteOptions a, UnityUITextMeshProGlyphHelper.TMProSpriteOptions b)
			{
				return !(a == b);
			}
		}

		[Serializable]
		public struct SpriteMaterialProperties
		{
			[SerializeField]
			[Tooltip("Sprite material color.")]
			private Color _color;

			public Color color
			{
				get
				{
					return this._color;
				}
				set
				{
					this._color = value;
				}
			}

			public static UnityUITextMeshProGlyphHelper.SpriteMaterialProperties Default
			{
				get
				{
					return new UnityUITextMeshProGlyphHelper.SpriteMaterialProperties
					{
						_color = Color.white
					};
				}
			}
		}

		private interface ITMProSprite
		{
			uint id { get; set; }

			float width { get; set; }

			float height { get; set; }

			float xOffset { get; set; }

			float yOffset { get; set; }

			float xAdvance { get; set; }

			Vector2 position { get; set; }

			Vector2 pivot { get; set; }

			float scale { get; set; }

			string name { get; set; }

			uint unicode { get; set; }

			int hashCode { get; set; }

			Sprite sprite { get; set; }
		}

		private interface ITMProSpriteAsset
		{
			int spriteCount { get; }

			Texture spriteSheet { get; set; }

			TMP_SpriteAsset GetSpriteAsset();

			UnityUITextMeshProGlyphHelper.ITMProSprite GetSprite(int index);

			void AddSprite(UnityUITextMeshProGlyphHelper.ITMProSprite sprite);

			bool Contains(string spriteName);

			void Clear();

			void UpdateLookupTables();

			void Destroy();
		}

		private static class TMProAssetVersionHelper
		{
			private static bool _isVersionSupportedChecked;

			private static bool CheckVersionSupported()
			{
				bool flag = UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.CheckVersionSupported();
				if (UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper._isVersionSupportedChecked)
				{
					return flag;
				}
				UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper._isVersionSupportedChecked = true;
				return flag;
			}

			public static UnityUITextMeshProGlyphHelper.ITMProSprite CreateSprite()
			{
				if (!UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper.CheckVersionSupported())
				{
					return new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0();
				}
				return new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0();
			}

			public static UnityUITextMeshProGlyphHelper.ITMProSpriteAsset CreateSpriteAsset()
			{
				if (!UnityUITextMeshProGlyphHelper.TMProAssetVersionHelper.CheckVersionSupported())
				{
					return new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0.TMPro_SpriteAsset();
				}
				return new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteAsset();
			}
		}

		private class TMProSprite_AssetV1_0_0 : UnityUITextMeshProGlyphHelper.ITMProSprite
		{
			public TMP_Sprite spriteInfo;

			public TMProSprite_AssetV1_0_0()
			{
				this.spriteInfo = new TMP_Sprite();
			}

			public uint id
			{
				get
				{
					return (uint)this.spriteInfo.id;
				}
				set
				{
					this.spriteInfo.id = (int)value;
				}
			}

			public float width
			{
				get
				{
					return this.spriteInfo.width;
				}
				set
				{
					this.spriteInfo.width = value;
				}
			}

			public float height
			{
				get
				{
					return this.spriteInfo.height;
				}
				set
				{
					this.spriteInfo.height = value;
				}
			}

			public float xOffset
			{
				get
				{
					return this.spriteInfo.xOffset;
				}
				set
				{
					this.spriteInfo.xOffset = value;
				}
			}

			public float yOffset
			{
				get
				{
					return this.spriteInfo.yOffset;
				}
				set
				{
					this.spriteInfo.yOffset = value;
				}
			}

			public float xAdvance
			{
				get
				{
					return this.spriteInfo.xAdvance;
				}
				set
				{
					this.spriteInfo.xAdvance = value;
				}
			}

			public Vector2 position
			{
				get
				{
					return new Vector2(this.spriteInfo.x, this.spriteInfo.y);
				}
				set
				{
					this.spriteInfo.x = value.x;
					this.spriteInfo.y = value.y;
				}
			}

			public Vector2 pivot
			{
				get
				{
					return this.spriteInfo.pivot;
				}
				set
				{
					this.spriteInfo.pivot = value;
				}
			}

			public float scale
			{
				get
				{
					return this.spriteInfo.scale;
				}
				set
				{
					this.spriteInfo.scale = value;
				}
			}

			public string name
			{
				get
				{
					return this.spriteInfo.name;
				}
				set
				{
					this.spriteInfo.name = value;
				}
			}

			public uint unicode
			{
				get
				{
					return (uint)this.spriteInfo.unicode;
				}
				set
				{
					this.spriteInfo.unicode = (int)value;
				}
			}

			public int hashCode
			{
				get
				{
					return this.spriteInfo.hashCode;
				}
				set
				{
					this.spriteInfo.hashCode = value;
				}
			}

			public Sprite sprite
			{
				get
				{
					return this.spriteInfo.sprite;
				}
				set
				{
					this.spriteInfo.sprite = value;
				}
			}

			public class TMPro_SpriteAsset : UnityUITextMeshProGlyphHelper.ITMProSpriteAsset
			{
				private TMP_SpriteAsset _spriteAsset;

				private readonly List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0> _sprites;

				public int spriteCount
				{
					get
					{
						return this._sprites.Count;
					}
				}

				public Texture spriteSheet
				{
					get
					{
						return this._spriteAsset.spriteSheet;
					}
					set
					{
						this._spriteAsset.spriteSheet = value;
					}
				}

				public TMPro_SpriteAsset()
				{
					this._spriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
					this._spriteAsset.hideFlags = HideFlags.DontSave;
					if (this._spriteAsset.spriteInfoList == null)
					{
						this._spriteAsset.spriteInfoList = new List<TMP_Sprite>();
					}
					this._sprites = new List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0>();
				}

				public TMP_SpriteAsset GetSpriteAsset()
				{
					return this._spriteAsset;
				}

				public UnityUITextMeshProGlyphHelper.ITMProSprite GetSprite(int index)
				{
					if (index >= this._sprites.Count)
					{
						return null;
					}
					return this._sprites[index];
				}

				public void AddSprite(UnityUITextMeshProGlyphHelper.ITMProSprite sprite)
				{
					UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0 tmproSprite_AssetV1_0_ = sprite as UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_0_0;
					if (sprite == null)
					{
						throw new ArgumentException();
					}
					tmproSprite_AssetV1_0_.spriteInfo.id = this._spriteAsset.spriteInfoList.Count;
					this._spriteAsset.spriteInfoList.Add(tmproSprite_AssetV1_0_.spriteInfo);
					this._sprites.Add(tmproSprite_AssetV1_0_);
				}

				public void Clear()
				{
					this._spriteAsset.spriteInfoList.Clear();
					this._sprites.Clear();
				}

				public bool Contains(string spriteName)
				{
					int count = this._sprites.Count;
					for (int i = 0; i < count; i++)
					{
						if (string.Equals(this._sprites[i].name, spriteName, StringComparison.Ordinal))
						{
							return true;
						}
					}
					return false;
				}

				public void UpdateLookupTables()
				{
					this._spriteAsset.UpdateLookupTables();
				}

				public void Destroy()
				{
					if (this._spriteAsset == null)
					{
						return;
					}
					Object.Destroy(this._spriteAsset);
					this._spriteAsset = null;
				}
			}
		}

		private class TMProSprite_AssetV1_1_0 : UnityUITextMeshProGlyphHelper.ITMProSprite
		{
			private readonly UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph _spriteGlyph;

			private readonly UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter _spriteCharacter;

			private static bool? s_isVersionSupported;

			public TMProSprite_AssetV1_1_0()
			{
				this._spriteGlyph = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph();
				this._spriteCharacter = new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter();
				this._spriteCharacter.glyph = this._spriteGlyph.source;
			}

			public UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph spriteGlyph
			{
				get
				{
					return this._spriteGlyph;
				}
			}

			public UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter spriteCharacter
			{
				get
				{
					return this._spriteCharacter;
				}
			}

			public uint id
			{
				get
				{
					return this._spriteGlyph.source.index;
				}
				set
				{
					this._spriteGlyph.source.index = value;
					this._spriteCharacter.glyphIndex = value;
				}
			}

			public float width
			{
				get
				{
					return this._spriteGlyph.source.metrics.width;
				}
				set
				{
					GlyphMetrics metrics = this._spriteGlyph.source.metrics;
					metrics.width = value;
					this._spriteGlyph.source.metrics = metrics;
					GlyphRect glyphRect = this._spriteGlyph.source.glyphRect;
					glyphRect.width = (int)value;
					this._spriteGlyph.source.glyphRect = glyphRect;
				}
			}

			public float height
			{
				get
				{
					return this._spriteGlyph.source.metrics.height;
				}
				set
				{
					GlyphMetrics metrics = this._spriteGlyph.source.metrics;
					metrics.height = value;
					this._spriteGlyph.source.metrics = metrics;
					GlyphRect glyphRect = this._spriteGlyph.source.glyphRect;
					glyphRect.height = (int)value;
					this._spriteGlyph.source.glyphRect = glyphRect;
				}
			}

			public float xOffset
			{
				get
				{
					return this._spriteGlyph.source.metrics.horizontalBearingX;
				}
				set
				{
					GlyphMetrics metrics = this._spriteGlyph.source.metrics;
					metrics.horizontalBearingX = value;
					this._spriteGlyph.source.metrics = metrics;
				}
			}

			public float yOffset
			{
				get
				{
					return this._spriteGlyph.source.metrics.horizontalBearingY;
				}
				set
				{
					GlyphMetrics metrics = this._spriteGlyph.source.metrics;
					metrics.horizontalBearingY = value;
					this._spriteGlyph.source.metrics = metrics;
				}
			}

			public float xAdvance
			{
				get
				{
					return this._spriteGlyph.source.metrics.horizontalAdvance;
				}
				set
				{
					GlyphMetrics metrics = this._spriteGlyph.source.metrics;
					metrics.horizontalAdvance = value;
					this._spriteGlyph.source.metrics = metrics;
				}
			}

			public Vector2 position
			{
				get
				{
					GlyphRect glyphRect = this._spriteGlyph.source.glyphRect;
					return new Vector2((float)glyphRect.x, (float)glyphRect.y);
				}
				set
				{
					GlyphRect glyphRect = this._spriteGlyph.source.glyphRect;
					glyphRect.x = (int)value.x;
					glyphRect.y = (int)value.y;
					this._spriteGlyph.source.glyphRect = glyphRect;
				}
			}

			public Vector2 pivot
			{
				get
				{
					return default(Vector2);
				}
				set
				{
				}
			}

			public float scale
			{
				get
				{
					return this._spriteCharacter.scale;
				}
				set
				{
					this._spriteCharacter.scale = value;
				}
			}

			public string name
			{
				get
				{
					return this._spriteCharacter.name;
				}
				set
				{
					this._spriteCharacter.name = value;
				}
			}

			public uint unicode
			{
				get
				{
					return this._spriteCharacter.unicode;
				}
				set
				{
					this._spriteCharacter.unicode = value;
				}
			}

			public int hashCode
			{
				get
				{
					return 0;
				}
				set
				{
				}
			}

			public Sprite sprite
			{
				get
				{
					return this._spriteGlyph.sprite;
				}
				set
				{
					this._spriteGlyph.sprite = value;
				}
			}

			public static bool CheckVersionSupported()
			{
				if (UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.s_isVersionSupported != null)
				{
					return UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.s_isVersionSupported.Value;
				}
				try
				{
					new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter();
					new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph();
					new UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteAsset();
					UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.s_isVersionSupported = new bool?(true);
				}
				catch
				{
					UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.s_isVersionSupported = new bool?(false);
				}
				return UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.s_isVersionSupported.Value;
			}

			public class TMPro_SpriteCharacter
			{
				private const string typeFullName = "TMPro.TMP_SpriteCharacter";

				private readonly object _source;

				private readonly PropertyInfo _glyph;

				private readonly PropertyInfo _unicode;

				private readonly PropertyInfo _name;

				private readonly PropertyInfo _scale;

				private readonly PropertyInfo _glyphIndex;

				private static Type s_type;

				public object source
				{
					get
					{
						return this._source;
					}
				}

				public Glyph glyph
				{
					get
					{
						return (Glyph)this._glyph.GetValue(this._source);
					}
					set
					{
						this._glyph.SetValue(this._source, value);
					}
				}

				public uint unicode
				{
					get
					{
						return (uint)this._unicode.GetValue(this._source);
					}
					set
					{
						if (value == 0U)
						{
							value = 65534U;
						}
						this._unicode.SetValue(this._source, value);
					}
				}

				public string name
				{
					get
					{
						return (string)this._name.GetValue(this._source);
					}
					set
					{
						this._name.SetValue(this._source, value);
					}
				}

				public float scale
				{
					get
					{
						return (float)this._scale.GetValue(this._source);
					}
					set
					{
						this._scale.SetValue(this._source, value);
					}
				}

				public uint glyphIndex
				{
					get
					{
						return (uint)this._glyphIndex.GetValue(this._source);
					}
					set
					{
						this._glyphIndex.SetValue(this._source, value);
					}
				}

				public TMPro_SpriteCharacter()
				{
					Type reflectedType = UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter.GetReflectedType();
					if (reflectedType == null)
					{
						throw new ArgumentNullException("type");
					}
					this._source = Activator.CreateInstance(reflectedType);
					if (this._source == null)
					{
						throw new ArgumentNullException("source");
					}
					this._glyph = reflectedType.GetProperty("glyph", BindingFlags.Instance | BindingFlags.Public);
					if (this._glyph == null)
					{
						throw new ArgumentNullException("glyph");
					}
					this._unicode = reflectedType.GetProperty("unicode", BindingFlags.Instance | BindingFlags.Public);
					if (this._unicode == null)
					{
						throw new ArgumentNullException("unicode");
					}
					this._name = reflectedType.GetProperty("name", BindingFlags.Instance | BindingFlags.Public);
					if (this._name == null)
					{
						throw new ArgumentNullException("name");
					}
					this._scale = reflectedType.GetProperty("scale", BindingFlags.Instance | BindingFlags.Public);
					if (this._scale == null)
					{
						throw new ArgumentNullException("scale");
					}
					this._glyphIndex = reflectedType.GetProperty("glyphIndex", BindingFlags.Instance | BindingFlags.Public);
					if (this._glyphIndex == null)
					{
						throw new ArgumentNullException("glyphIndex");
					}
				}

				private static Type GetReflectedType()
				{
					if (UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter.s_type != null)
					{
						return UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter.s_type;
					}
					Type[] types = typeof(TMP_SpriteAsset).Assembly.GetTypes();
					if (types == null)
					{
						return null;
					}
					for (int i = 0; i < types.Length; i++)
					{
						if (string.Equals(types[i].FullName, "TMPro.TMP_SpriteCharacter"))
						{
							UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter.s_type = types[i];
							break;
						}
					}
					return UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteCharacter.s_type;
				}
			}

			public class TMPro_SpriteGlyph
			{
				private const string typeFullName = "TMPro.TMP_SpriteGlyph";

				private readonly Glyph _source;

				private readonly FieldInfo _sprite;

				private static Type s_type;

				public Glyph source
				{
					get
					{
						return this._source;
					}
				}

				public Sprite sprite
				{
					get
					{
						return (Sprite)this._sprite.GetValue(this._source);
					}
					set
					{
						this._sprite.SetValue(this._source, value);
					}
				}

				public TMPro_SpriteGlyph()
				{
					Type reflectedType = UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph.GetReflectedType();
					if (reflectedType == null)
					{
						throw new ArgumentNullException("type");
					}
					this._source = (Glyph)Activator.CreateInstance(reflectedType);
					if (this._source == null)
					{
						throw new ArgumentNullException("glyph");
					}
					this._sprite = reflectedType.GetField("sprite", BindingFlags.Instance | BindingFlags.Public);
					if (this._sprite == null)
					{
						throw new ArgumentNullException("sprite");
					}
					UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph.Initialize(this._source);
				}

				private static Type GetReflectedType()
				{
					if (UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph.s_type != null)
					{
						return UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph.s_type;
					}
					Type[] types = typeof(TMP_SpriteAsset).Assembly.GetTypes();
					if (types == null)
					{
						return null;
					}
					for (int i = 0; i < types.Length; i++)
					{
						if (string.Equals(types[i].FullName, "TMPro.TMP_SpriteGlyph"))
						{
							UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph.s_type = types[i];
							break;
						}
					}
					return UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0.TMPro_SpriteGlyph.s_type;
				}

				private static void Initialize(Glyph glyph)
				{
					glyph.scale = 1f;
					glyph.atlasIndex = 0;
				}
			}

			public class TMPro_SpriteAsset : UnityUITextMeshProGlyphHelper.ITMProSpriteAsset
			{
				private readonly PropertyInfo _spriteCharacterTable;

				private readonly PropertyInfo _spriteGlyphTable;

				private readonly IList _spriteCharacterTableList;

				private readonly IList _spriteGlyphTableList;

				private readonly List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0> _sprites;

				private TMP_SpriteAsset _spriteAsset;

				public int spriteCount
				{
					get
					{
						return this._sprites.Count;
					}
				}

				public Texture spriteSheet
				{
					get
					{
						return this._spriteAsset.spriteSheet;
					}
					set
					{
						this._spriteAsset.spriteSheet = value;
					}
				}

				public TMPro_SpriteAsset()
				{
					this._spriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
					this._spriteAsset.hideFlags = HideFlags.DontSave;
					Type typeFromHandle = typeof(TMP_SpriteAsset);
					if (typeFromHandle == null)
					{
						throw new ArgumentNullException("type");
					}
					PropertyInfo property = typeFromHandle.GetProperty("version", BindingFlags.Instance | BindingFlags.Public);
					if (property == null)
					{
						throw new ArgumentNullException("version");
					}
					property.SetValue(this._spriteAsset, "1.1.0");
					this._spriteCharacterTable = typeFromHandle.GetProperty("spriteCharacterTable", BindingFlags.Instance | BindingFlags.Public);
					if (this._spriteCharacterTable == null)
					{
						throw new ArgumentNullException("spriteCharacterTable");
					}
					this._spriteCharacterTableList = (IList)this._spriteCharacterTable.GetValue(this._spriteAsset);
					if (this._spriteCharacterTableList == null)
					{
						throw new ArgumentNullException("spriteCharacterTableList");
					}
					this._spriteGlyphTable = typeFromHandle.GetProperty("spriteGlyphTable", BindingFlags.Instance | BindingFlags.Public);
					if (this._spriteGlyphTable == null)
					{
						throw new ArgumentNullException("spriteGlyphTable");
					}
					this._spriteGlyphTableList = (IList)this._spriteGlyphTable.GetValue(this._spriteAsset);
					if (this._spriteGlyphTableList == null)
					{
						throw new ArgumentNullException("spriteGlyphTableList");
					}
					this._sprites = new List<UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0>();
				}

				public TMP_SpriteAsset GetSpriteAsset()
				{
					return this._spriteAsset;
				}

				public UnityUITextMeshProGlyphHelper.ITMProSprite GetSprite(int index)
				{
					if (index >= this._sprites.Count)
					{
						return null;
					}
					return this._sprites[index];
				}

				public void AddSprite(UnityUITextMeshProGlyphHelper.ITMProSprite sprite)
				{
					UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0 tmproSprite_AssetV1_1_ = sprite as UnityUITextMeshProGlyphHelper.TMProSprite_AssetV1_1_0;
					if (tmproSprite_AssetV1_1_ == null)
					{
						throw new ArgumentException();
					}
					tmproSprite_AssetV1_1_.id = (uint)this._spriteCharacterTableList.Count;
					this._spriteCharacterTableList.Add(tmproSprite_AssetV1_1_.spriteCharacter.source);
					this._spriteGlyphTableList.Add(tmproSprite_AssetV1_1_.spriteGlyph.source);
					this._sprites.Add(tmproSprite_AssetV1_1_);
				}

				public void Clear()
				{
					this._spriteCharacterTableList.Clear();
					this._spriteGlyphTableList.Clear();
					this._sprites.Clear();
				}

				public bool Contains(string spriteName)
				{
					int count = this._sprites.Count;
					for (int i = 0; i < count; i++)
					{
						if (string.Equals(this._sprites[i].name, spriteName, StringComparison.Ordinal))
						{
							return true;
						}
					}
					return false;
				}

				public void UpdateLookupTables()
				{
					this._spriteAsset.UpdateLookupTables();
				}

				public void Destroy()
				{
					if (this._spriteAsset == null)
					{
						return;
					}
					Object.Destroy(this._spriteAsset);
					this._spriteAsset = null;
				}
			}
		}

		private enum DisplayType
		{
			Glyph,
			Text,
			GlyphOrText
		}
	}
}
