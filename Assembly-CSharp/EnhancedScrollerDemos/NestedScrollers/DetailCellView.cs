using System;
using EnhancedUI.EnhancedScroller;
using UnityEngine.UI;

namespace EnhancedScrollerDemos.NestedScrollers
{
	public class DetailCellView : EnhancedScrollerCellView
	{
		public Text someTextText;

		public void SetData(DetailData data)
		{
			this.someTextText.text = data.someText;
		}
	}
}
