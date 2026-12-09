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
			if (text != null)
			{
				if (!(text == "ScrollingMenu"))
				{
					if (!(text == "Load"))
					{
						if (!(text == "Traits"))
						{
							if (!(text == "Items"))
							{
								if (!(text == "Abilities"))
								{
									if (text == "LevelEditorLoad")
									{
										this.myScroller.ReloadData(1f - this.gc.levelEditor.scrollBarLoad.value);
									}
								}
								else
								{
									this.myScroller.ReloadData(1f - this.characterCreation.scrollBarAbilities.value);
								}
							}
							else
							{
								this.myScroller.ReloadData(1f - this.characterCreation.scrollBarItems.value);
							}
						}
						else
						{
							this.myScroller.ReloadData(1f - this.characterCreation.scrollBarTraits.value);
						}
					}
					else
					{
						this.myScroller.ReloadData(1f - this.characterCreation.scrollBarLoad.value);
					}
				}
				else
				{
					this.myScroller.ReloadData(1f - this.scrollingMenu.scrollBar.value);
				}
			}
		}
	}

	public int GetNumberOfCells(EnhancedScroller scroller)
	{
		string text = this.menuType;
		if (text != null)
		{
			if (text == "ScrollingMenu")
			{
				return this.scrollingMenu.buttonsData.Count;
			}
			if (text == "Load")
			{
				return this.characterCreation.buttonsDataLoad.Count;
			}
			if (text == "Traits")
			{
				return this.characterCreation.buttonsDataTraits.Count;
			}
			if (text == "Items")
			{
				return this.characterCreation.buttonsDataItems.Count;
			}
			if (text == "Abilities")
			{
				return this.characterCreation.buttonsDataAbilities.Count;
			}
			if (text == "LevelEditorLoad")
			{
				return this.gc.levelEditor.buttonsDataLoad.Count;
			}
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
		if (text != null)
		{
			if (!(text == "ScrollingMenu"))
			{
				if (!(text == "Load"))
				{
					if (!(text == "Traits"))
					{
						if (!(text == "Items"))
						{
							if (!(text == "Abilities"))
							{
								if (text == "LevelEditorLoad")
								{
									buttonHelper.RefreshContent(this.gc.levelEditor.buttonsDataLoad[dataIndex]);
								}
							}
							else
							{
								buttonHelper.RefreshContent(this.characterCreation.buttonsDataAbilities[dataIndex]);
							}
						}
						else
						{
							buttonHelper.RefreshContent(this.characterCreation.buttonsDataItems[dataIndex]);
						}
					}
					else
					{
						buttonHelper.RefreshContent(this.characterCreation.buttonsDataTraits[dataIndex]);
					}
				}
				else
				{
					buttonHelper.RefreshContent(this.characterCreation.buttonsDataLoad[dataIndex]);
				}
			}
			else
			{
				buttonHelper.RefreshContent(this.scrollingMenu.buttonsData[dataIndex]);
			}
		}
		return buttonHelper;
	}
}
