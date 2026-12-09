using System;
using System.Collections.Generic;
using UnityEngine;

namespace Google2u
{
	public class SampleDialogMap : Google2uComponentBase, IGoogle2uDB
	{
		public string[] rowNames = new string[] { "DLG_MINEBOT", "DLG_BUZZERBOT" };

		public List<SampleDialogMapRow> Rows = new List<SampleDialogMapRow>();

		public override void AddRowGeneric(List<string> input)
		{
			this.Rows.Add(new SampleDialogMapRow(input[0], input[1], input[2]));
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
				google2uRow = this.Rows[(int)Enum.Parse(typeof(SampleDialogMap.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return google2uRow;
		}

		public IGoogle2uRow GetGenRow(SampleDialogMap.rowIds in_RowID)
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

		public SampleDialogMapRow GetRow(SampleDialogMap.rowIds in_RowID)
		{
			SampleDialogMapRow sampleDialogMapRow = null;
			try
			{
				sampleDialogMapRow = this.Rows[(int)in_RowID];
			}
			catch (KeyNotFoundException ex)
			{
				Debug.LogError(in_RowID.ToString() + " not found: " + ex.Message);
			}
			return sampleDialogMapRow;
		}

		public SampleDialogMapRow GetRow(string in_RowString)
		{
			SampleDialogMapRow sampleDialogMapRow = null;
			try
			{
				sampleDialogMapRow = this.Rows[(int)Enum.Parse(typeof(SampleDialogMap.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return sampleDialogMapRow;
		}

		public enum rowIds
		{
			DLG_MINEBOT,
			DLG_BUZZERBOT
		}
	}
}
