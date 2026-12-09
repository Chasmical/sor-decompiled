using System;
using UnityEngine;
using UnityEngine.Networking;

public class ObjectMultExtra : ObjectMult
{
	public new void RevertAllVars()
	{
		this.oma.NetworkrandomSeedLetter = string.Empty;
		this.oma.NetworkrandomSeedNum = 0;
		this.oma.clientDifficulty = 0;
		this.oma.curLevel = 0;
		this.oma.curLevelEndless = 0;
		this.oma.levelFeeling = 0;
		this.oma.levelType = 0;
		this.oma.hasTracks = false;
		this.oma.quickGame = false;
		this.oma.NetworkserverVersion = string.Empty;
		this.oma.pvp = false;
		this.oma.serverInitiallyFull = false;
		this.oma.notReadyToEnterLevel = false;
		this.oma.finishedLevel = false;
		this.oma.NetworkmultPos = Vector2.zero;
		this.oma.NetworkfinalDest = Vector2.zero;
		this.oma.hidden = false;
		this.oma.sittingDir = 0;
		this.oma.didAsk = false;
		this.oma.NetworkclockTime = 0;
		this.oma.relPlayer2 = 0;
		this.oma.relPlayer3 = 0;
		this.oma.relPlayer4 = 0;
		this.oma.bodyColor = 0;
		this.oma.NetworkbodyType = string.Empty;
		this.oma.legsColor = 0;
		this.oma.eyesType = 0;
		this.oma.eyesColor = 0;
		this.oma.startingHeadPiece = 0;
		this.oma.NetworkrealName = string.Empty;
		this.oma.effectsOnSpawn = false;
	}

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2;
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
