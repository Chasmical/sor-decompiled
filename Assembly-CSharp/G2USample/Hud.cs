using System;
using System.Diagnostics;
using UnityEngine;

namespace G2USample
{
	public class Hud : MonoBehaviour
	{
		private GameObject _Database;

		public static string Language = "en";

		public static BaseAIScript CurAiScript;

		private SampleLocalization _Localization;

		private Rect _Message = new Rect(0.1f, 0.1f, 0.8f, 0.1f);

		private Rect _MessageRect = default(Rect);

		public Rect SpawnButton = new Rect(0.01f, 0.01f, 0.1f, 0.1f);

		private Rect _SpawnButtonRect = default(Rect);

		public Rect EnglishButton = new Rect(0.3f, 0.01f, 0.1f, 0.1f);

		private Rect _EnglishButtonRect = default(Rect);

		public Rect SpanishButton = new Rect(0.4f, 0.01f, 0.1f, 0.1f);

		private Rect _SpanishButtonRect = default(Rect);

		public Rect FrenchButton = new Rect(0.5f, 0.01f, 0.1f, 0.1f);

		private Rect _FrenchButtonRect = default(Rect);

		public Rect StatsRect = new Rect(0.1f, 0.7f, 0.5f, 0.3f);

		private Rect _StatsRect = default(Rect);

		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Hud.OnSpawnClicked OnSpawn;

		private void Start()
		{
			this._Database = GameObject.Find("Google2uDatabase");
			this._Localization = SampleLocalization.Instance;
		}

		private void Update()
		{
			int width = Screen.width;
			int height = Screen.height;
			this._MessageRect.height = (float)height * this._Message.height;
			this._MessageRect.width = (float)width * this._Message.width;
			this._MessageRect.x = (float)width * this._Message.x;
			this._MessageRect.y = (float)height * this._Message.y;
			this._SpawnButtonRect.height = (float)height * this.SpawnButton.height;
			this._SpawnButtonRect.width = (float)width * this.SpawnButton.width;
			this._SpawnButtonRect.x = (float)width * this.SpawnButton.x;
			this._SpawnButtonRect.y = (float)height * this.SpawnButton.y;
			this._EnglishButtonRect.height = (float)height * this.EnglishButton.height;
			this._EnglishButtonRect.width = (float)width * this.EnglishButton.width;
			this._EnglishButtonRect.x = (float)width * this.EnglishButton.x;
			this._EnglishButtonRect.y = (float)height * this.EnglishButton.y;
			this._SpanishButtonRect.height = (float)height * this.SpanishButton.height;
			this._SpanishButtonRect.width = (float)width * this.SpanishButton.width;
			this._SpanishButtonRect.x = (float)width * this.SpanishButton.x;
			this._SpanishButtonRect.y = (float)height * this.SpanishButton.y;
			this._FrenchButtonRect.height = (float)height * this.FrenchButton.height;
			this._FrenchButtonRect.width = (float)width * this.FrenchButton.width;
			this._FrenchButtonRect.x = (float)width * this.FrenchButton.x;
			this._FrenchButtonRect.y = (float)height * this.FrenchButton.y;
			this._StatsRect.height = (float)height * this.StatsRect.height;
			this._StatsRect.width = (float)width * this.StatsRect.width;
			this._StatsRect.x = (float)width * this.StatsRect.x;
			this._StatsRect.y = (float)height * this.StatsRect.y;
		}

		private void OnGUI()
		{
			if (this._Database == null)
			{
				GUI.Label(this._MessageRect, "Google2uDatabase not found in the scene.");
				return;
			}
			if (this._Localization == null)
			{
				GUI.Label(this._MessageRect, "Localization not found");
				return;
			}
			if (GUI.Button(this._SpawnButtonRect, this._Localization.GetRow(SampleLocalization.rowIds.STR_SPAWN).GetStringData(Hud.Language)) && this.OnSpawn != null)
			{
				this.OnSpawn();
			}
			if (GUI.Button(this._EnglishButtonRect, this._Localization.GetRow(SampleLocalization.rowIds.STR_ENGLISH).GetStringData(Hud.Language)))
			{
				Hud.Language = "en";
			}
			if (GUI.Button(this._SpanishButtonRect, this._Localization.GetRow(SampleLocalization.rowIds.STR_SPANISH).GetStringData(Hud.Language)))
			{
				Hud.Language = "es";
			}
			if (GUI.Button(this._FrenchButtonRect, this._Localization.GetRow(SampleLocalization.rowIds.STR_FRENCH).GetStringData(Hud.Language)))
			{
				Hud.Language = "fr";
			}
			if (Hud.CurAiScript != null)
			{
				string text = this._Localization.GetRow(SampleLocalization.rowIds.STR_NAME).GetStringData(Hud.Language) + ": " + Hud.CurAiScript.BotName;
				string text2 = this._Localization.GetRow(SampleLocalization.rowIds.STR_LEVEL).GetStringData(Hud.Language) + ": " + Hud.CurAiScript.BotLevel;
				string text3 = this._Localization.GetRow(SampleLocalization.rowIds.STR_HEALTH).GetStringData(Hud.Language) + ": " + Hud.CurAiScript.Health;
				string text4 = this._Localization.GetRow(SampleLocalization.rowIds.STR_WEAPON).GetStringData(Hud.Language) + ": " + this._Localization.GetRow(Hud.CurAiScript.WeaponID).GetStringData(Hud.Language);
				GUI.Label(this._StatsRect, string.Concat(new string[]
				{
					text,
					Environment.NewLine,
					text2,
					Environment.NewLine,
					text3,
					Environment.NewLine,
					text4
				}));
			}
		}

		public delegate void OnSpawnClicked();
	}
}
