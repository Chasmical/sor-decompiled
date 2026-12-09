using System;

[Serializable]
public class ObjectVar
{
	public bool fourDirection;

	public bool shiftTowardWalls;

	public bool shiftTowardWallsExclusive;

	public bool faceAwayFromWalls;

	public bool faceAwayFromWallsFlipEW;

	public float shiftAmountN;

	public float shiftAmountS;

	public float shiftAmountEW;

	public bool onFloor;

	public bool onShadowLayer;

	public int initialSpawns;

	public bool simpleObject;

	public bool moveUpSlightly;

	public string originalName;

	public bool beneathPlayer;
}
