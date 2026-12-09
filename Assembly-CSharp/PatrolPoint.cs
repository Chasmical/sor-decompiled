using System;

public class PatrolPoint : PlayfieldObject
{
	public int patrolNum;

	public int pointNum;

	private void Start()
	{
		this.originalLocation = this.tr.position;
		this.curPosition = this.tr.position;
		GameController.gameController.patrolPointList.Add(this);
	}
}
