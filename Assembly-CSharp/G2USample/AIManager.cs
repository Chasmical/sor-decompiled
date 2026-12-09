using System;
using Google2u;
using UnityEngine;

namespace G2USample
{
	public class AIManager : MonoBehaviour
	{
		public GameObject pMineBot;

		public GameObject pBuzzBot;

		public GameObject[] pSpawnPoints;

		public GameObject pMessageBubble;

		private SampleCharacters _Db;

		private SampleDialogMap _DialogMap;

		private SampleWeapons _Weapons;

		private Hud _hud;

		private void Start()
		{
			GameObject gameObject = GameObject.Find("HudCamera");
			if (gameObject != null)
			{
				this._hud = gameObject.GetComponent<Hud>();
				this._hud.OnSpawn += this.OnSpawn;
			}
			this._Db = base.GetComponent<SampleCharacters>();
			this._DialogMap = base.GetComponent<SampleDialogMap>();
			this._Weapons = base.GetComponent<SampleWeapons>();
		}

		private void OnSpawn()
		{
			if (this._Db == null)
			{
				return;
			}
			int count = this._Db.Rows.Count;
			foreach (GameObject gameObject in this.pSpawnPoints)
			{
				int num = global::UnityEngine.Random.Range(0, count);
				SampleCharactersRow sampleCharactersRow = this._Db.Rows[num];
				SampleDialogMapRow row = this._DialogMap.GetRow(sampleCharactersRow._Dialog);
				SampleWeaponsRow row2 = this._Weapons.GetRow(sampleCharactersRow._Weapon);
				SampleSpawnPoint component = gameObject.GetComponent<SampleSpawnPoint>();
				component.DoSpawn(sampleCharactersRow, row, row2, this);
			}
		}

		private void Update()
		{
		}
	}
}
