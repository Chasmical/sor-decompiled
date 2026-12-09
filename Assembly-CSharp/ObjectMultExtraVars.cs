using System;

public class ObjectMultExtraVars : ObjectMultExtra
{
	public new void RevertAllVars()
	{
		this.oma.NetworkgameCode = "";
		this.oma.levelTheme = -1;
		this.oma.NetworkbigQuestObjectCount = 0;
		this.oma.bigQuestObjectCountTotal = 0;
		this.oma.NetworkbigQuestTarget1 = "";
		this.oma.NetworkbigQuestTarget2 = "";
		this.oma.continues = 0;
		this.oma.NetworkoriginalName = "";
		this.oma.hasMayorBadge = false;
		this.oma.secretWerewolf = false;
		this.oma.assassinTarget = false;
		this.oma.assassinTargetExtra = false;
		this.oma.offeredOfficeDrone = false;
		this.oma.cantDoMoreTasks = false;
		this.oma.endingCrowdAgent = 0;
		this.oma.mayorTurnover = 0;
		this.oma.defaultGoalCode = 0;
		this.oma.superSpecialAbility = false;
		this.oma.equippedSpecialAbility = 0;
		this.oma.diminutive = false;
		this.oma.previousDiminutive = false;
		this.oma.shirtless = false;
		this.oma.previousShirtless = false;
		this.oma.pantsless = false;
		this.oma.previousPantsless = false;
	}

	public override bool Weaved()
	{
		return true;
	}
}
