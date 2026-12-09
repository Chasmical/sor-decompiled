using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rewired.Glyphs.UnityUI
{
	public abstract class UnityUIControllerElementGlyphBase : ControllerElementGlyphBase
	{
		private static GameObject s_defaultGlyphOrTextPrefab;

		private static Func<GameObject> s_defaultGlyphOrTextPrefabProvider;

		protected override GameObject GetDefaultGlyphOrTextPrefab()
		{
			return UnityUIControllerElementGlyphBase.defaultGlyphOrTextPrefab;
		}

		public static GameObject defaultGlyphOrTextPrefab
		{
			get
			{
				if (!(UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefab != null))
				{
					return UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefab = UnityUIControllerElementGlyphBase.CreateDefaultGlyphOrTextPrefab();
				}
				return UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefab;
			}
			set
			{
				UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefab = value;
			}
		}

		public static Func<GameObject> defaultGlyphOrTextPrefabProvider
		{
			get
			{
				return UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefabProvider;
			}
			set
			{
				UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefabProvider = value;
			}
		}

		private static GameObject CreateDefaultGlyphOrTextPrefab()
		{
			if (UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefabProvider != null)
			{
				return UnityUIControllerElementGlyphBase.s_defaultGlyphOrTextPrefabProvider();
			}
			GameObject gameObject = new GameObject("Glyph or text prefab");
			gameObject.hideFlags = HideFlags.HideAndDontSave;
			Object.DontDestroyOnLoad(gameObject);
			UnityUIGlyphOrText unityUIGlyphOrText = gameObject.AddComponent<UnityUIGlyphOrText>();
			VerticalLayoutGroup verticalLayoutGroup = gameObject.AddComponent<VerticalLayoutGroup>();
			verticalLayoutGroup.childControlHeight = true;
			verticalLayoutGroup.childControlWidth = true;
			verticalLayoutGroup.childForceExpandHeight = true;
			verticalLayoutGroup.childForceExpandWidth = true;
			GameObject gameObject2 = new GameObject("Glyph");
			gameObject2.hideFlags = HideFlags.HideAndDontSave;
			gameObject2.transform.SetParent(gameObject.transform, false);
			Image image = gameObject2.AddComponent<Image>();
			image.preserveAspect = true;
			unityUIGlyphOrText.glyphComponent = image;
			GameObject gameObject3 = new GameObject("Text");
			gameObject3.hideFlags = HideFlags.HideAndDontSave;
			gameObject3.transform.SetParent(gameObject.transform, false);
			Text text = gameObject3.AddComponent<Text>();
			text.alignment = TextAnchor.MiddleCenter;
			text.fontSize = 32;
			text.resizeTextForBestFit = true;
			text.resizeTextMinSize = 10;
			text.resizeTextMaxSize = 32;
			text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
			text.raycastTarget = false;
			unityUIGlyphOrText.textComponent = text;
			return gameObject;
		}
	}
}
