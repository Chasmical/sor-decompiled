using System;
using System.Text;
using Rewired.UI;
using UnityEngine.EventSystems;

namespace Rewired.Integration.UnityUI
{
	public class PlayerPointerEventData : PointerEventData
	{
		public int playerId { get; set; }

		public int inputSourceIndex { get; set; }

		public IMouseInputSource mouseSource { get; set; }

		public ITouchInputSource touchSource { get; set; }

		public PointerEventType sourceType { get; set; }

		public int buttonIndex { get; set; }

		public PlayerPointerEventData(EventSystem eventSystem)
			: base(eventSystem)
		{
			this.playerId = -1;
			this.inputSourceIndex = -1;
			this.buttonIndex = -1;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<b>Player Id</b>: " + this.playerId);
			stringBuilder.AppendLine("<b>Mouse Source</b>: " + this.mouseSource);
			stringBuilder.AppendLine("<b>Input Source Index</b>: " + this.inputSourceIndex);
			stringBuilder.AppendLine("<b>Touch Source/b>: " + this.touchSource);
			stringBuilder.AppendLine("<b>Source Type</b>: " + this.sourceType);
			stringBuilder.AppendLine("<b>Button Index</b>: " + this.buttonIndex);
			stringBuilder.Append(base.ToString());
			return stringBuilder.ToString();
		}
	}
}
