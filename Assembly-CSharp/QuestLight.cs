using System;

[Serializable]
public class QuestLight
{
	public string questType;

	public string questFlavor;

	public string questText;

	public int questGiverID;

	public bool hasQuestGiver;

	public string questGiverName;

	public float questGiverPosX;

	public float questGiverPosY;

	public int questEnderID;

	public bool hasQuestEnder;

	public string questEnderName;

	public float questEnderPosX;

	public float questEnderPosY;

	public int playerID;

	public int questTarget1ID;

	public int questTarget2ID;

	public int questTarget3ID;

	public string questTarget1Type;

	public string questTarget2Type;

	public string questTarget3Type;

	public string questTarget1NameReal;

	public string questTarget2NameReal;

	public string questTarget3NameReal;

	public float questTarget1PosX;

	public float questTarget2PosX;

	public float questTarget3PosX;

	public float questTarget1PosY;

	public float questTarget2PosY;

	public float questTarget3PosY;

	public bool[] questTargetDestroyed;

	public bool[] questTargetDead;

	public bool[] questTargetZombified;

	public InvItemLight targetItem;

	public string questTargetName1;

	public string questTargetName2;

	public string questTargetName3;

	public InvItemLight reward1;

	public InvItemLight reward2;

	public InvItemLight startingItem1;

	public InvItemLight startingItem2;

	public int chunkQuestGiver;

	public int chunkQuestEnder;

	public int chunkTarget;

	public int totalTargets;

	public string targetIDName;

	public bool tookRetrieveTarget;

	public string questStatus = "NotAccepted";

	public questStatusType questStatusCode;

	public bool wasAccepted;

	public string failureReason;

	public int questSlotNum;

	public int[] playerTally;

	public int[] itemsDestroyed;

	public int chosenChunkID;

	public int ownerID;

	public int[] ownerIDs;

	public bool discovered;

	public bool setTeleportOnce;

	public bool[] killedOnQuest;

	public bool[] angeredOnQuest;

	public bool boughtItem;

	public int questNum;

	public int extraVar;
}
