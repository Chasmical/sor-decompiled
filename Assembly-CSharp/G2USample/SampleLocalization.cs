using System;
using System.Collections.Generic;
using Google2u;
using UnityEngine;

namespace G2USample
{
	public sealed class SampleLocalization : IGoogle2uDB
	{
		public string[] rowNames = new string[]
		{
			"STR_MINE_DMG_0", "STR_MINE_DMG_1", "STR_BUZZ_DMG_0", "STR_BUZZ_DMG_1", "STR_MINE_DST_0", "STR_MINE_DST_1", "STR_BUZZ_DST_0", "STR_BUZZ_DST_1", "STR_NAME", "STR_LEVEL",
			"STR_HEALTH", "STR_WEAPON", "STR_SPAWN", "STR_ENGLISH", "STR_SPANISH", "STR_FRENCH", "STR_SELFDESTRUCT", "STR_LASER"
		};

		public List<SampleLocalizationRow> Rows = new List<SampleLocalizationRow>();

		public static SampleLocalization Instance
		{
			get
			{
				return SampleLocalization.NestedSampleLocalization.instance;
			}
		}

		private SampleLocalization()
		{
			this.Rows.Add(new SampleLocalizationRow("STR_MINE_DMG_0", "Ouch", "¡Ay", "Aie"));
			this.Rows.Add(new SampleLocalizationRow("STR_MINE_DMG_1", "Stop That", "Stop That", "Arrête Ça"));
			this.Rows.Add(new SampleLocalizationRow("STR_BUZZ_DMG_0", "No", "No", "Aucun"));
			this.Rows.Add(new SampleLocalizationRow("STR_BUZZ_DMG_1", "Wait", "Esperar", "Attendez"));
			this.Rows.Add(new SampleLocalizationRow("STR_MINE_DST_0", "Destroy!", "Destruye!", "Destroy!"));
			this.Rows.Add(new SampleLocalizationRow("STR_MINE_DST_1", "Self Destruct!", "Auto Destrucción!", "Self Destruct!"));
			this.Rows.Add(new SampleLocalizationRow("STR_BUZZ_DST_0", "Failing", "Defecto", "Défaut"));
			this.Rows.Add(new SampleLocalizationRow("STR_BUZZ_DST_1", "Does Not Compute", "No computa", "Ne calcule pas"));
			this.Rows.Add(new SampleLocalizationRow("STR_NAME", "Name", "Nombre", "Nom"));
			this.Rows.Add(new SampleLocalizationRow("STR_LEVEL", "Level", "Nivel", "Niveau"));
			this.Rows.Add(new SampleLocalizationRow("STR_HEALTH", "Health", "Salud", "Santé"));
			this.Rows.Add(new SampleLocalizationRow("STR_WEAPON", "Weapon", "Arma", "Arme"));
			this.Rows.Add(new SampleLocalizationRow("STR_SPAWN", "Spawn", "Desovar", "Frai"));
			this.Rows.Add(new SampleLocalizationRow("STR_ENGLISH", "English", "Inglés", "Anglais"));
			this.Rows.Add(new SampleLocalizationRow("STR_SPANISH", "Spanish", "Español", "Espagnol"));
			this.Rows.Add(new SampleLocalizationRow("STR_FRENCH", "French", "Francés", "Français"));
			this.Rows.Add(new SampleLocalizationRow("STR_SELFDESTRUCT", "Self-Destruct", "Auto Destrucción", "Self-Destruct"));
			this.Rows.Add(new SampleLocalizationRow("STR_LASER", "Laser", "Láser", "Laser"));
		}

		public IGoogle2uRow GetGenRow(string in_RowString)
		{
			IGoogle2uRow google2uRow = null;
			try
			{
				google2uRow = this.Rows[(int)Enum.Parse(typeof(SampleLocalization.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return google2uRow;
		}

		public IGoogle2uRow GetGenRow(SampleLocalization.rowIds in_RowID)
		{
			IGoogle2uRow google2uRow = null;
			try
			{
				google2uRow = this.Rows[(int)in_RowID];
			}
			catch (KeyNotFoundException ex)
			{
				Debug.LogError(in_RowID.ToString() + " not found: " + ex.Message);
			}
			return google2uRow;
		}

		public SampleLocalizationRow GetRow(SampleLocalization.rowIds in_RowID)
		{
			SampleLocalizationRow sampleLocalizationRow = null;
			try
			{
				sampleLocalizationRow = this.Rows[(int)in_RowID];
			}
			catch (KeyNotFoundException ex)
			{
				Debug.LogError(in_RowID.ToString() + " not found: " + ex.Message);
			}
			return sampleLocalizationRow;
		}

		public SampleLocalizationRow GetRow(string in_RowString)
		{
			SampleLocalizationRow sampleLocalizationRow = null;
			try
			{
				sampleLocalizationRow = this.Rows[(int)Enum.Parse(typeof(SampleLocalization.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return sampleLocalizationRow;
		}

		public enum rowIds
		{
			STR_MINE_DMG_0,
			STR_MINE_DMG_1,
			STR_BUZZ_DMG_0,
			STR_BUZZ_DMG_1,
			STR_MINE_DST_0,
			STR_MINE_DST_1,
			STR_BUZZ_DST_0,
			STR_BUZZ_DST_1,
			STR_NAME,
			STR_LEVEL,
			STR_HEALTH,
			STR_WEAPON,
			STR_SPAWN,
			STR_ENGLISH,
			STR_SPANISH,
			STR_FRENCH,
			STR_SELFDESTRUCT,
			STR_LASER
		}

		private class NestedSampleLocalization
		{
			internal static readonly SampleLocalization instance = new SampleLocalization();
		}
	}
}
