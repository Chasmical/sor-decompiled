using System;
using System.Collections.Generic;
using EnhancedUI.EnhancedScroller;
using UnityEngine;

public class ScrollerController : MonoBehaviour, IEnhancedScrollerDelegate
{
	public GameController gc;

	private List<ButtonData> myButtonsData;

	public EnhancedScroller myScroller;

	public ButtonHelper scrollingMenuButtonPrefab;

	public ScrollingMenu scrollingMenu;

	public CharacterCreation characterCreation;

	public string menuType;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.scrollingMenu = base.transform.parent.GetComponent<ScrollingMenu>();
		this.characterCreation = base.transform.parent.transform.parent.GetComponent<CharacterCreation>();
	}

	public void RefreshMenuData(bool justLoadedMenu)
	{
		this.myScroller.Delegate = this;
		if (justLoadedMenu)
		{
			this.myScroller.ReloadData(0f);
		}
		else
		{
			string text = this.menuType;
			switch (text)
			{
			case "ScrollingMenu":
				this.myScroller.ReloadData(1f - this.scrollingMenu.scrollBar.value);
				break;
			case "Load":
				this.myScroller.ReloadData(1f - this.characterCreation.scrollBarLoad.value);
				break;
			case "Traits":
				this.myScroller.ReloadData(1f - this.characterCreation.scrollBarTraits.value);
				break;
			case "Items":
				this.myScroller.ReloadData(1f - this.characterCreation.scrollBarItems.value);
				break;
			case "Abilities":
				this.myScroller.ReloadData(1f - this.characterCreation.scrollBarAbilities.value);
				break;
			case "BigQuest":
				this.myScroller.ReloadData(1f - this.characterCreation.scrollBarBigQuests.value);
				break;
			case "LevelEditorLoad":
				this.myScroller.ReloadData(1f - this.gc.levelEditor.scrollBarLoad.value);
				break;
			}
		}
	}

	public int GetNumberOfCells(EnhancedScroller scroller)
	{
		string text = this.menuType;
		switch (text)
		{
		case "ScrollingMenu":
			return this.scrollingMenu.buttonsData.Count;
		case "Load":
			return this.characterCreation.buttonsDataLoad.Count;
		case "Traits":
			return this.characterCreation.buttonsDataTraits.Count;
		case "Items":
			return this.characterCreation.buttonsDataItems.Count;
		case "Abilities":
			return this.characterCreation.buttonsDataAbilities.Count;
		case "BigQuest":
			return this.characterCreation.buttonsDataBigQuests.Count;
		case "LevelEditorLoad":
			return this.gc.levelEditor.buttonsDataLoad.Count;
		}
		return 0;
	}

	public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
	{
		return 46f;
	}

	public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
	{
		ButtonHelper buttonHelper = scroller.GetCellView(this.scrollingMenuButtonPrefab) as ButtonHelper;
		string text = this.menuType;
		switch (text)
		{
		case "ScrollingMenu":
			buttonHelper.RefreshContent(this.scrollingMenu.buttonsData[dataIndex]);
			break;
		case "Load":
			buttonHelper.RefreshContent(this.characterCreation.buttonsDataLoad[dataIndex]);
			break;
		case "Traits":
			buttonHelper.RefreshContent(this.characterCreation.buttonsDataTraits[dataIndex]);
			break;
		case "Items":
			buttonHelper.RefreshContent(this.characterCreation.buttonsDataItems[dataIndex]);
			break;
		case "Abilities":
			buttonHelper.RefreshContent(this.characterCreation.buttonsDataAbilities[dataIndex]);
			break;
		case "BigQuest":
			buttonHelper.RefreshContent(this.characterCreation.buttonsDataBigQuests[dataIndex]);
			break;
		case "LevelEditorLoad":
			buttonHelper.RefreshContent(this.gc.levelEditor.buttonsDataLoad[dataIndex]);
			break;
		}
		return buttonHelper;
	}
}
