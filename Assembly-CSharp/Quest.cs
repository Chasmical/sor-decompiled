using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Quest
{
	public string questType;

	public string questFlavor;

	public string questText;

	public Agent questGiver;

	public bool hasQuestGiver;

	public Agent questEnder;

	public bool hasQuestEnder;

	public Agent player;

	public PlayfieldObject questTarget1;

	public PlayfieldObject questTarget2;

	public PlayfieldObject questTarget3;

	public InvItem targetItem;

	public string questTargetName1;

	public string questTargetName2;

	public string questTargetName3;

	public InvItem reward1;

	public InvItem reward2;

	public InvItem startingItem1;

	public InvItem startingItem2;

	public int chunkQuestGiver;

	public int chunkQuestEnder;

	public int chunkTarget;

	public int totalTargets;

	public string targetIDName;

	public bool tookRetrieveTarget;

	public string previousQuestStatus;

	public string questStatus = "NotAccepted";

	public questStatusType questStatusCode;

	public questStatusType previousQuestStatusCode;

	public bool wasAccepted;

	public string failureReason;

	public int triggerPoint;

	public int triggerPoint2;

	public int triggerPoint3;

	public List<QuestMarker> lineQuestMarkers = new List<QuestMarker>();

	public QuestSlot questSlot;

	public int questSlotNum;

	public int[] playerTally;

	public int[] itemsDestroyed;

	public Chunk chosenChunk;

	public int chosenChunkID;

	public int ownerID;

	public List<int> ownerIDs = new List<int>();

	public bool discovered;

	public bool setTeleportOnce;

	public bool setupQuestMarkers;

	public float lostItemBuffer;

	public bool createdLists;

	public List<Agent> questAgentList = new List<Agent>();

	public List<ObjectReal> questObjectList = new List<ObjectReal>();

	public Sprite targetAgentSprite;

	public Sprite targetAgent2Sprite;

	public Sprite targetObjectSprite;

	public Sprite targetItemSprite;

	public Sprite startingItem1Sprite;

	public Sprite startingItem2Sprite;

	public Sprite reward1Sprite;

	public Sprite reward2Sprite;

	public bool[] killedOnQuest;

	public bool[] angeredOnQuest;

	public bool boughtItem;

	public ChooseQuestButton chooseQuestButton;

	public ChooseQuestButton chooseQuestButton2;

	public int questNum;

	public int extraVar;
}
