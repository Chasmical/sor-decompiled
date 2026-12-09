using System;
using System.Collections.Generic;
using UnityEngine;

namespace Google2u
{
	public class SampleWeapons : Google2uComponentBase, IGoogle2uDB
	{
		public string[] rowNames = new string[] { "WP_SELFDESTRUCT", "WP_LASER" };

		public List<SampleWeaponsRow> Rows = new List<SampleWeaponsRow>();

		public override void AddRowGeneric(List<string> input)
		{
			this.Rows.Add(new SampleWeaponsRow(input[0], input[1], input[2], input[3], input[4], input[5]));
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
				google2uRow = this.Rows[(int)Enum.Parse(typeof(SampleWeapons.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return google2uRow;
		}

		public IGoogle2uRow GetGenRow(SampleWeapons.rowIds in_RowID)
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

		public SampleWeaponsRow GetRow(SampleWeapons.rowIds in_RowID)
		{
			SampleWeaponsRow sampleWeaponsRow = null;
			try
			{
				sampleWeaponsRow = this.Rows[(int)in_RowID];
			}
			catch (KeyNotFoundException ex)
			{
				Debug.LogError(in_RowID.ToString() + " not found: " + ex.Message);
			}
			return sampleWeaponsRow;
		}

		public SampleWeaponsRow GetRow(string in_RowString)
		{
			SampleWeaponsRow sampleWeaponsRow = null;
			try
			{
				sampleWeaponsRow = this.Rows[(int)Enum.Parse(typeof(SampleWeapons.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return sampleWeaponsRow;
		}

		public enum rowIds
		{
			WP_SELFDESTRUCT,
			WP_LASER
		}
	}
}
