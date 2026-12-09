using System;
using UnityEngine;

public class SkillBarDynamicText : MonoBehaviour
{
	private SkillBar skillBar;

	private Animator animator;

	public void Awake()
	{
		this.skillBar = base.transform.parent.transform.parent.GetComponent<SkillBar>();
		this.animator = base.GetComponent<Animator>();
		this.animator.enabled = false;
	}

	public void EndText()
	{
		this.skillBar.TextAnimationEnded();
	}
}
