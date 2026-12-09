using System;
using UnityEngine;

namespace Google2u
{
	public class SampleMouseCursor : MonoBehaviour
	{
		public GameObject CursorDatabaseObj;

		public IGoogle2uDB CursorDatabase;

		public string CursorName;

		public int CursorDamage;

		public Texture2D cursorTexture;

		public CursorMode cursorMode;

		public Vector2 hotSpot = Vector2.zero;

		public void SetCursor(string in_cursorId)
		{
			if (this.CursorDatabase == null && this.CursorDatabaseObj != null)
			{
				Component[] components = this.CursorDatabaseObj.GetComponents<Component>();
				foreach (Component component in components)
				{
					string text = component.ToString();
					if (text.ToLower().Contains("samplecursor"))
					{
						this.CursorDatabase = component as IGoogle2uDB;
						break;
					}
				}
			}
			if (this.CursorDatabase == null)
			{
				return;
			}
			IGoogle2uRow genRow = this.CursorDatabase.GetGenRow(in_cursorId);
			if (genRow == null)
			{
				return;
			}
			this.CursorName = genRow.GetStringData("_ReticleName");
			int num = 0;
			int.TryParse(genRow.GetStringData("_ReticleDamage"), out num);
			this.CursorDamage = num;
			string stringData = genRow.GetStringData("_ReticleTextureName");
			if (!string.IsNullOrEmpty(stringData))
			{
				this.cursorTexture = Resources.Load(stringData) as Texture2D;
			}
			if (this.cursorTexture != null)
			{
				Cursor.SetCursor(this.cursorTexture, this.hotSpot, this.cursorMode);
			}
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Alpha1))
			{
				this.SetCursor("RETICLE_001");
			}
			if (Input.GetKeyDown(KeyCode.Alpha2))
			{
				this.SetCursor("RETICLE_002");
			}
			if (Input.GetKeyDown(KeyCode.Alpha3))
			{
				this.SetCursor("RETICLE_003");
			}
		}

		private void OnMouseEnter()
		{
			if (this.cursorTexture != null)
			{
				Cursor.SetCursor(this.cursorTexture, this.hotSpot, this.cursorMode);
			}
		}

		private void OnMouseExit()
		{
			Cursor.SetCursor(null, Vector2.zero, this.cursorMode);
		}
	}
}
