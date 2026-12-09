using System;
using EnhancedUI.EnhancedScroller;
using UnityEngine.UI;

namespace EnhancedScrollerDemos.JumpToDemo
{
	public class CellView : EnhancedScrollerCellView
	{
		public Text cellText;

		public void SetData(Data data)
		{
			this.cellText.text = data.cellText;
		}
	}
}
