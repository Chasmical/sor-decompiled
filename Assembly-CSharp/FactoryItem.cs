using System;
using System.Collections.Generic;
using UnityEngine;

public class FactoryItem : MonoBehaviour
{
	private GameController gc;

	private List<ConveyorBelt> conveyorBeltList;

	private Transform tr;

	private Item item;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.conveyorBeltList = this.gc.conveyorBeltList;
		this.item = base.GetComponent<Item>();
		this.gc.factoryItemList.Add(this);
	}
}
