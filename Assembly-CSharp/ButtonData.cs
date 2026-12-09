using System;
using UnityEngine;

public class ButtonData : IComparable<ButtonData>
{
	public string menuType;

	public string scrollingButtonType;

	public bool isActive = true;

	public bool scrollingHighlighted;

	public bool scrollingHighlighted2;

	public bool scrollingHighlighted3;

	public bool scrollingHighlighted4;

	public bool interactable = true;

	public Sprite highlightedSprite;

	public MainGUI mainGUI;

	public WorldSpaceGUI worldSpaceGUI;

	public ScrollingMenu scrollingMenu;

	public CharacterCreation characterCreation;

	public Canvas canvas;

	public bool hasCanvas;

	public bool resizeTextForBestFit;

	public int scrollingButtonNum;

	public Agent agent;

	public Unlock scrollingButtonUnlock;

	public InvItem scrollingButtonItem;

	public Trait scrollingButtonTrait;

	public string scrollingButtonAgentName;

	public string scrollingButtonConfigName;

	public string scrollingButtonLevelFeeling;

	public int canvasGroupAlpha = 1;

	public string buttonText;

	public SaveCharacterData saveCharacterData;

	public ChunkData chunkData;

	public LevelData levelData;

	public CampaignData campaignData;

	public ChunkPackData chunkPackData;

	public int CompareTo(ButtonData otherData)
	{
		return this.buttonText.CompareTo(otherData.buttonText);
	}
}
