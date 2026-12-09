using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class StatusEffectDisplayPiece
{
	public GameObject go;

	public StatusEffect statusEffect;

	public Trait trait;

	public Text myText;

	public Transform tr;

	public bool isDone;

	public bool isTrait;
}
