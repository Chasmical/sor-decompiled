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
			return;
		}
		string text = this.menuType;
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1510512515U)
			{
				if (num != 1410078509U)
				{
					if (num != 1429762865U)
					{
						if (num != 1510512515U)
						{
							return;
						}
						if (!(text == "ScrollingMenu"))
						{
							return;
						}
						this.myScroller.ReloadData(1f - this.scrollingMenu.scrollBar.value);
						return;
					}
					else
					{
						if (!(text == "BigQuest"))
						{
							return;
						}
						this.myScroller.ReloadData(1f - this.characterCreation.scrollBarBigQuests.value);
						return;
					}
				}
				else
				{
					if (!(text == "Abilities"))
					{
						return;
					}
					this.myScroller.ReloadData(1f - this.characterCreation.scrollBarAbilities.value);
					return;
				}
			}
			else if (num <= 3505326888U)
			{
				if (num != 1756340745U)
				{
					if (num != 3505326888U)
					{
						return;
					}
					if (!(text == "Traits"))
					{
						return;
					}
					this.myScroller.ReloadData(1f - this.characterCreation.scrollBarTraits.value);
					return;
				}
				else
				{
					if (!(text == "Load"))
					{
						return;
					}
					this.myScroller.ReloadData(1f - this.characterCreation.scrollBarLoad.value);
					return;
				}
			}
			else if (num != 3761649711U)
			{
				if (num != 3872033292U)
				{
					return;
				}
				if (!(text == "LevelEditorLoad"))
				{
					return;
				}
				this.myScroller.ReloadData(1f - this.gc.levelEditor.scrollBarLoad.value);
			}
			else
			{
				if (!(text == "Items"))
				{
					return;
				}
				this.myScroller.ReloadData(1f - this.characterCreation.scrollBarItems.value);
				return;
			}
		}
	}

	public int GetNumberOfCells(EnhancedScroller scroller)
	{
		string text = this.menuType;
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1510512515U)
			{
				if (num != 1410078509U)
				{
					if (num != 1429762865U)
					{
						if (num == 1510512515U)
						{
							if (text == "ScrollingMenu")
							{
								return this.scrollingMenu.buttonsData.Count;
							}
						}
					}
					else if (text == "BigQuest")
					{
						return this.characterCreation.buttonsDataBigQuests.Count;
					}
				}
				else if (text == "Abilities")
				{
					return this.characterCreation.buttonsDataAbilities.Count;
				}
			}
			else if (num <= 3505326888U)
			{
				if (num != 1756340745U)
				{
					if (num == 3505326888U)
					{
						if (text == "Traits")
						{
							return this.characterCreation.buttonsDataTraits.Count;
						}
					}
				}
				else if (text == "Load")
				{
					return this.characterCreation.buttonsDataLoad.Count;
				}
			}
			else if (num != 3761649711U)
			{
				if (num == 3872033292U)
				{
					if (text == "LevelEditorLoad")
					{
						return this.gc.levelEditor.buttonsDataLoad.Count;
					}
				}
			}
			else if (text == "Items")
			{
				return this.characterCreation.buttonsDataItems.Count;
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
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1510512515U)
			{
				if (num != 1410078509U)
				{
					if (num != 1429762865U)
					{
						if (num == 1510512515U)
						{
							if (text == "ScrollingMenu")
							{
								buttonHelper.RefreshContent(this.scrollingMenu.buttonsData[dataIndex]);
							}
						}
					}
					else if (text == "BigQuest")
					{
						buttonHelper.RefreshContent(this.characterCreation.buttonsDataBigQuests[dataIndex]);
					}
				}
				else if (text == "Abilities")
				{
					buttonHelper.RefreshContent(this.characterCreation.buttonsDataAbilities[dataIndex]);
				}
			}
			else if (num <= 3505326888U)
			{
				if (num != 1756340745U)
				{
					if (num == 3505326888U)
					{
						if (text == "Traits")
						{
							buttonHelper.RefreshContent(this.characterCreation.buttonsDataTraits[dataIndex]);
						}
					}
				}
				else if (text == "Load")
				{
					buttonHelper.RefreshContent(this.characterCreation.buttonsDataLoad[dataIndex]);
				}
			}
			else if (num != 3761649711U)
			{
				if (num == 3872033292U)
				{
					if (text == "LevelEditorLoad")
					{
						buttonHelper.RefreshContent(this.gc.levelEditor.buttonsDataLoad[dataIndex]);
					}
				}
			}
			else if (text == "Items")
			{
				buttonHelper.RefreshContent(this.characterCreation.buttonsDataItems[dataIndex]);
			}
		}
		return buttonHelper;
	}
}
