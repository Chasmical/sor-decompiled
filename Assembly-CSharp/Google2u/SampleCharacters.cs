using System;
using System.Collections.Generic;
using UnityEngine;

namespace Google2u
{
	public class SampleCharacters : Google2uComponentBase, IGoogle2uDB
	{
		public string[] rowNames = new string[] { "AI_MINEBOT_LIGHT", "AI_MINEBOT_HEAVY", "AI_BUZZERBOT_LIGHT", "AI_BUZZERBOT_HEAVY" };

		public List<SampleCharactersRow> Rows = new List<SampleCharactersRow>();

		public override void AddRowGeneric(List<string> input)
		{
			this.Rows.Add(new SampleCharactersRow(input[0], input[1], input[2], input[3], input[4], input[5], input[6], input[7], input[8], input[9], input[10], input[11]));
		}

		public override void Clear()
		{
			this.Rows.Clear();
		}

		public IGoogle2uRow GetGenRow(string in_RowString)
		{
			IGoogle2uRow google2uRow = null;
			try
			{
				google2uRow = this.Rows[(int)Enum.Parse(typeof(SampleCharacters.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return google2uRow;
		}

		public IGoogle2uRow GetGenRow(SampleCharacters.rowIds in_RowID)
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

		public SampleCharactersRow GetRow(SampleCharacters.rowIds in_RowID)
		{
			SampleCharactersRow sampleCharactersRow = null;
			try
			{
				sampleCharactersRow = this.Rows[(int)in_RowID];
			}
			catch (KeyNotFoundException ex)
			{
				Debug.LogError(in_RowID.ToString() + " not found: " + ex.Message);
			}
			return sampleCharactersRow;
		}

		public SampleCharactersRow GetRow(string in_RowString)
		{
			SampleCharactersRow sampleCharactersRow = null;
			try
			{
				sampleCharactersRow = this.Rows[(int)Enum.Parse(typeof(SampleCharacters.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return sampleCharactersRow;
		}

		public enum rowIds
		{
			AI_MINEBOT_LIGHT,
			AI_MINEBOT_HEAVY,
			AI_BUZZERBOT_LIGHT,
			AI_BUZZERBOT_HEAVY
		}
	}
}
