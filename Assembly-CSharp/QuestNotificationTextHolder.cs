using System;
using UnityEngine;

public class QuestNotificationTextHolder : MonoBehaviour
{
	private QuestNotification questNotification;

	private void Start()
	{
		this.questNotification = base.transform.parent.GetComponent<QuestNotification>();
	}

	public void AnimationCompleted()
	{
		this.questNotification.messageOnScreen = false;
	}
}
