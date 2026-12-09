using System;
using UnityEngine;

public class SkillBarDynamicText : MonoBehaviour
{
	private SkillBar skillBar;

	public void Awake()
	{
		this.skillBar = base.transform.parent.transform.parent.GetComponent<SkillBar>();
	}

	public void EndText()
	{
		this.skillBar.TextAnimationEnded();
	}
}
