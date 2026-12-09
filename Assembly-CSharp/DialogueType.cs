using System;
using System.Collections.Generic;

[Serializable]
public class DialogueType
{
	public string className;

	public List<string> dialogueStartBattle = new List<string>();

	public List<string> dialogueFleeBattle = new List<string>();

	public List<string> dialogueFleeDanger = new List<string>();

	public List<string> dialogueInteract = new List<string>();

	public List<string> dialogueInteractB = new List<string>();

	public List<string> dialogueInteractC = new List<string>();

	public List<string> dialogueInteractHB = new List<string>();

	public List<string> dialogueNoiseReact = new List<string>();

	public List<string> dialogueIdle = new List<string>();
}
