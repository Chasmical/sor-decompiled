using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class MyInputModule : StandaloneInputModule
{
	public GameObject m_TargetObject;

	public bool WhileDown;

	public bool OnRelease;

	private void Update()
	{
	}

	public override void Process()
	{
		if (this.m_TargetObject != null)
		{
			if (this.WhileDown)
			{
				ExecuteEvents.Execute<ISelectHandler>(this.m_TargetObject, new BaseEventData(base.eventSystem), ExecuteEvents.selectHandler);
			}
			else if (this.OnRelease)
			{
				ExecuteEvents.Execute<IDeselectHandler>(this.m_TargetObject, new BaseEventData(base.eventSystem), ExecuteEvents.deselectHandler);
				this.OnRelease = false;
			}
		}
		base.Process();
	}
}
