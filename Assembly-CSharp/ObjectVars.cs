using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectVars : MonoBehaviour
{
	private GameController gc;

	public Dictionary<string, ObjectVar> objectVarDic = new Dictionary<string, ObjectVar>();

	public Vector2 curColliderOffset;

	public Vector2 curColliderSize;

	private void Awake()
	{
		this.gc = GameController.gameController;
		ObjectVar objectVar = new ObjectVar();
		this.objectVarDic.Add("AirConditioner", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("AlarmButton", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Altar", objectVar);
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("AmbientObject", objectVar);
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("AmmoDispenser", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 2;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("AmmoDispenserB", objectVar);
		objectVar.originalName = "AmmoDispenser";
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ArcadeGame", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.initialSpawns = 10;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ArcadeGameB", objectVar);
		objectVar.originalName = "ArcadeGame";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ATMMachine", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 2;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ATMMachineB", objectVar);
		objectVar.originalName = "ATMMachine";
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("AugmentationBooth", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 2;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("AugmentationBoothB", objectVar);
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Barbecue", objectVar);
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("BarbedWire", objectVar);
		objectVar.initialSpawns = 30;
		objectVar.simpleObject = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("BarbedWireB", objectVar);
		objectVar.originalName = "BarbedWire";
		objectVar.initialSpawns = 30;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Bars", objectVar);
		objectVar.initialSpawns = 30;
		objectVar.simpleObject = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("BarsB", objectVar);
		objectVar.originalName = "Bars";
		objectVar.initialSpawns = 30;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("BarStool", objectVar);
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Bathtub", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 5;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Bed", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWallsFlipEW = true;
		objectVar.beneathPlayer = true;
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Bench", objectVar);
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Billboard", objectVar);
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Boulder", objectVar);
		objectVar.initialSpawns = 5;
		objectVar.simpleObject = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("BoulderSmall", objectVar);
		objectVar.initialSpawns = 5;
		objectVar.simpleObject = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("BridgeObject", objectVar);
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Bush", objectVar);
		objectVar.initialSpawns = 10;
		objectVar.simpleObject = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Campfire", objectVar);
		objectVar.onFloor = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("CapsuleMachine", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 2;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Chair", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ChairB", objectVar);
		objectVar.originalName = "Chair";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Chair2", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Chair2B", objectVar);
		objectVar.originalName = "Chair2";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ChestBasic", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("CloneMachine", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 2;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("CloneMachineB", objectVar);
		objectVar.originalName = "CloneMachine";
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Computer", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.initialSpawns = 5;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ComputerB", objectVar);
		objectVar.originalName = "Computer";
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("CornerCombatHelper", objectVar);
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("CornStalk", objectVar);
		objectVar.simpleObject = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Counter", objectVar);
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("CounterB", objectVar);
		objectVar.originalName = "Counter";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("CounterC", objectVar);
		objectVar.originalName = "Counter";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("CounterD", objectVar);
		objectVar.originalName = "Counter";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("CounterE", objectVar);
		objectVar.originalName = "Counter";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Crate", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Crusher", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("CrusherB", objectVar);
		objectVar.originalName = "Crusher";
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("DartTrap", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.onFloor = true;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Desk", objectVar);
		objectVar.fourDirection = true;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("DeskB", objectVar);
		objectVar.originalName = "Desk";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Door", objectVar);
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("DoorB", objectVar);
		objectVar.originalName = "Door";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("DoorC", objectVar);
		objectVar.originalName = "Door";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("DoorD", objectVar);
		objectVar.originalName = "Door";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("DoorE", objectVar);
		objectVar.originalName = "Door";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("DoorF", objectVar);
		objectVar.originalName = "Door";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("DoorG", objectVar);
		objectVar.originalName = "Door";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("DoorH", objectVar);
		objectVar.originalName = "Door";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("DoorHelper", objectVar);
		objectVar = new ObjectVar();
		this.objectVarDic.Add("DoorHelper2", objectVar);
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Elevator", objectVar);
		objectVar.initialSpawns = 2;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("EventTriggerFloor", objectVar);
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ExitPoint", objectVar);
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ExplodingBarrel", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("FakeObject", objectVar);
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Fan", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("FanMoving", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("FireballSpitter", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("FireHydrant", objectVar);
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Fireplace", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("FireSpewer", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.2f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("FireSpewerB", objectVar);
		objectVar.originalName = "FireSpewer";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("FlameGrate", objectVar);
		objectVar.onFloor = true;
		objectVar.initialSpawns = 20;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("FlamingBarrel", objectVar);
		objectVar.initialSpawns = 20;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Fountain", objectVar);
		objectVar = new ObjectVar();
		this.objectVarDic.Add("GasVent", objectVar);
		objectVar.onFloor = true;
		objectVar.initialSpawns = 20;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Generator", objectVar);
		objectVar.initialSpawns = 5;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Generator2", objectVar);
		objectVar.initialSpawns = 5;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Gravestone", objectVar);
		objectVar.initialSpawns = 20;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Jukebox", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.initialSpawns = 2;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("JukeboxB", objectVar);
		objectVar.originalName = "Jukebox";
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("KillerPlant", objectVar);
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Lamp", objectVar);
		objectVar.initialSpawns = 20;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Laser", objectVar);
		objectVar.onFloor = true;
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("LaserEmitter", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("LightObject", objectVar);
		objectVar.initialSpawns = 10;
		objectVar.simpleObject = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("LoadoutMachine", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 2;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("LoadoutMachineB", objectVar);
		objectVar.originalName = "LoadoutMachine";
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("LockdownWall", objectVar);
		objectVar.simpleObject = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("LockdownWallB", objectVar);
		objectVar.originalName = "LockdownWall";
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Manhole", objectVar);
		objectVar.onFloor = true;
		objectVar.initialSpawns = 10;
		objectVar.simpleObject = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Mine", objectVar);
		objectVar.onFloor = true;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("MineCart", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("MovieScreen", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.68f;
		objectVar.shiftAmountS = 0.12f;
		objectVar.shiftAmountEW = 0.4f;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("MovieScreenB", objectVar);
		objectVar.originalName = "MovieScreen";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("OverHoleProtector", objectVar);
		objectVar = new ObjectVar();
		this.objectVarDic.Add("PawnShopMachine", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 2;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("PawnShopMachineB", objectVar);
		objectVar.originalName = "PawnShopMachine";
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Pipe", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("PipeB", objectVar);
		objectVar.originalName = "Pipe";
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Plant", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Podium", objectVar);
		objectVar.initialSpawns = 1;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("PoliceBox", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 10;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("PoolTable", objectVar);
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("PowerBox", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 10;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Refrigerator", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 10;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("RefrigeratorB", objectVar);
		objectVar.originalName = "Refrigerator";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Safe", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("SafeB", objectVar);
		objectVar.originalName = "Safe";
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("SatelliteDish", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("SawBlade", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("SawBladeB", objectVar);
		objectVar.originalName = "SawBlade";
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("SecurityBot", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("SecurityCam", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Shelf", objectVar);
		objectVar.shiftTowardWallsExclusive = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.48f;
		objectVar.shiftAmountS = 0.12f;
		objectVar.shiftAmountEW = 0.32f;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ShelfB", objectVar);
		objectVar.originalName = "Shelf";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ShelfC", objectVar);
		objectVar.originalName = "Shelf";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ShelfD", objectVar);
		objectVar.originalName = "Shelf";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ShelfE", objectVar);
		objectVar.originalName = "Shelf";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Sign", objectVar);
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("SlimeBarrel", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("SlimePuddle", objectVar);
		objectVar.onFloor = true;
		objectVar.onShadowLayer = true;
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("SlotMachine", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.initialSpawns = 10;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("SlotMachineB", objectVar);
		objectVar.originalName = "SlotMachine";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Speaker", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.initialSpawns = 5;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("SpeakerB", objectVar);
		objectVar.originalName = "Speaker";
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("StartingPoint", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Statue", objectVar);
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Stove", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.4f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("StoveB", objectVar);
		objectVar.originalName = "Stove";
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("SwitchBasic", objectVar);
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("SwitchFloor", objectVar);
		objectVar.onFloor = true;
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Table", objectVar);
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("TableBig", objectVar);
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Television", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 10;
		objectVar.moveUpSlightly = true;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("TelevisionB", objectVar);
		objectVar.originalName = "Television";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Toilet", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("ToiletB", objectVar);
		objectVar.originalName = "Toilet";
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Train", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Transmogrifier", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("TrapDoor", objectVar);
		objectVar.onFloor = true;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("TrashCan", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Tree", objectVar);
		objectVar.initialSpawns = 20;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Tube", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("TubeB", objectVar);
		objectVar.originalName = "Tube";
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Turntables", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("TurntablesB", objectVar);
		objectVar.originalName = "Turntables";
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Turret", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 10;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Unlocker", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("VendorCart", objectVar);
		objectVar.fourDirection = true;
		objectVar.shiftTowardWalls = true;
		objectVar.faceAwayFromWalls = true;
		objectVar.shiftAmountN = 0.36f;
		objectVar.shiftAmountEW = 0.2f;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("WasteBasket", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 2;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("WaterPump", objectVar);
		objectVar.shiftTowardWalls = true;
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Well", objectVar);
		objectVar.initialSpawns = 5;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("Window", objectVar);
		objectVar.initialSpawns = 15;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("WindowB", objectVar);
		objectVar.originalName = "Window";
		objectVar.initialSpawns = 15;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("WindowC", objectVar);
		objectVar.originalName = "Window";
		objectVar.initialSpawns = 15;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("WindowD", objectVar);
		objectVar.originalName = "Window";
		objectVar.initialSpawns = 15;
		objectVar = new ObjectVar();
		this.objectVarDic.Add("WindowHelper", objectVar);
	}

	public Vector2 SetPosSizeEarly(SpawnerBasic mySpawner, Chunk startingChunkReal)
	{
		if (mySpawner.spawnerName == "Counter")
		{
			List<SpawnerBasic> list = new List<SpawnerBasic>();
			for (int i = 0; i < startingChunkReal.spawnerList.Count; i++)
			{
				SpawnerBasic spawnerBasic = startingChunkReal.spawnerList[i];
				if (spawnerBasic.spawnerName == "Counter")
				{
					list.Add(spawnerBasic);
				}
			}
		}
		return Vector2.zero;
	}

	public bool WallColliderExist(float newPosX, float newPosY)
	{
		return this.gc.tileInfo.GetTileData(new Vector2(newPosX, newPosY)).wallMaterialOriginal != wallMaterialType.None;
	}

	public bool ColliderExist(float newPosX, float newPosY, string colliderType)
	{
		for (int i = 0; i < this.gc.streamingWorldController.spawnerListOther.Count; i++)
		{
			SpawnerBasic spawnerBasic = this.gc.streamingWorldController.spawnerListOther[i];
			Vector2 vector = this.gc.streamingWorldController.spawnerListOtherPositions[i];
			if (new Vector2(newPosX, newPosY) == vector && spawnerBasic.spawnerName == colliderType)
			{
				return true;
			}
		}
		return false;
	}

	public bool ColliderExistPos(float newPosX, float newPosY, string colliderType)
	{
		List<Vector2> list = new List<Vector2>();
		if (colliderType == "Bars")
		{
			list = this.gc.streamingWorldController.barsList;
		}
		else if (colliderType == "BarbedWire")
		{
			list = this.gc.streamingWorldController.barbedWireList;
		}
		for (int i = 0; i < list.Count; i++)
		{
			Vector2 vector = list[i];
			if (vector.x == newPosX && vector.y == newPosY)
			{
				return true;
			}
		}
		return false;
	}

	public Vector2 SetInitialPos(Vector2 originalPosReal, Vector2 originalPos, string objectName, string dir, int chunkDirX, int chunkDirY, int chunkRotate)
	{
		Vector2 zero = Vector2.zero;
		this.curColliderOffset = Vector2.zero;
		this.curColliderSize = Vector2.zero;
		if (chunkDirX == 1)
		{
			originalPos = new Vector2(-originalPos.x, originalPos.y);
		}
		if (chunkDirY == 1)
		{
			originalPos = new Vector2(originalPos.x, -originalPos.y);
		}
		if (chunkRotate == 1)
		{
			originalPos = new Vector2(-originalPos.y, originalPos.x);
		}
		if (objectName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(objectName);
			if (num <= 2954451427U)
			{
				if (num != 508022386U)
				{
					if (num != 2295680585U)
					{
						if (num == 2954451427U)
						{
							if (objectName == "Shelf")
							{
								if (dir == "E" || dir == "W")
								{
									if (this.ColliderExist(originalPos.x, originalPos.y + 64f, objectName) && this.ColliderExist(originalPos.x, originalPos.y - 64f, objectName))
									{
										this.curColliderOffset = new Vector2(0f, 0f);
										this.curColliderSize = new Vector2(0.24f, 0.64f);
									}
									else if (this.ColliderExist(originalPos.x, originalPos.y + 64f, objectName))
									{
										this.curColliderOffset = new Vector2(0f, 0.12f);
										this.curColliderSize = new Vector2(0.24f, 0.4f);
									}
									else if (this.ColliderExist(originalPos.x, originalPos.y - 64f, objectName))
									{
										this.curColliderOffset = new Vector2(0f, -0.13f);
										this.curColliderSize = new Vector2(0.24f, 0.38f);
									}
									else
									{
										this.curColliderOffset = new Vector2(0f, 0.04f);
										this.curColliderSize = new Vector2(0.24f, 0.16f);
									}
								}
								else
								{
									this.curColliderOffset = new Vector2(0f, 0f);
									this.curColliderSize = new Vector2(0.56f, 0.64f);
								}
							}
						}
					}
					else if (objectName == "Door")
					{
						if (!(dir == "N") && !(dir == "S"))
						{
							zero = new Vector2(0f, 0.28f);
						}
					}
				}
				else if (objectName == "LockdownWall")
				{
					zero = new Vector2(0f, 0.24f);
				}
			}
			else if (num <= 3884331517U)
			{
				if (num != 2998535019U)
				{
					if (num == 3884331517U)
					{
						if (objectName == "Window")
						{
							if (!(dir == "N") && !(dir == "S"))
							{
								zero = new Vector2(0f, 0.28f);
							}
						}
					}
				}
				else if (objectName == "Bars")
				{
					if (this.ColliderExistPos(originalPos.x, originalPos.y + 1f, objectName) || this.ColliderExistPos(originalPos.x, originalPos.y - 1f, objectName))
					{
						zero = new Vector2(0f, 0.24f);
						this.curColliderSize = new Vector2(0.24f, 0.64f);
					}
					else if (this.WallColliderExist(originalPosReal.x, originalPosReal.y + 0.64f) || this.WallColliderExist(originalPosReal.x, originalPosReal.y - 0.64f))
					{
						zero = new Vector2(0f, 0.24f);
						this.curColliderSize = new Vector2(0.24f, 0.64f);
					}
				}
			}
			else if (num != 3890724716U)
			{
				if (num == 4228854723U)
				{
					if (objectName == "Counter")
					{
						if (!this.ColliderExist(originalPos.x + 64f, originalPos.y, objectName) && !this.ColliderExist(originalPos.x - 64f, originalPos.y, objectName) && !this.ColliderExist(originalPos.x, originalPos.y + 64f, objectName) && !this.ColliderExist(originalPos.x, originalPos.y - 64f, objectName))
						{
							this.curColliderOffset = new Vector2(0f, 0.02f);
							this.curColliderSize = new Vector2(0.64f, 0.12f);
						}
						else if (this.ColliderExist(originalPos.x + 64f, originalPos.y, objectName) && this.ColliderExist(originalPos.x - 64f, originalPos.y, objectName))
						{
							this.curColliderOffset = new Vector2(0f, 0.02f);
							this.curColliderSize = new Vector2(0.64f, 0.12f);
						}
						else if (this.ColliderExist(originalPos.x, originalPos.y + 64f, objectName) && this.ColliderExist(originalPos.x, originalPos.y - 64f, objectName))
						{
							this.curColliderOffset = new Vector2(0f, 0f);
							this.curColliderSize = new Vector2(0.36f, 0.64f);
						}
						else if (this.ColliderExist(originalPos.x + 64f, originalPos.y, objectName) && this.ColliderExist(originalPos.x, originalPos.y - 64f, objectName))
						{
							this.curColliderOffset = new Vector2(0f, -0.1f);
							this.curColliderSize = new Vector2(0.36f, 0.36f);
						}
						else if (this.ColliderExist(originalPos.x - 64f, originalPos.y, objectName) && this.ColliderExist(originalPos.x, originalPos.y - 64f, objectName))
						{
							this.curColliderOffset = new Vector2(0f, -0.1f);
							this.curColliderSize = new Vector2(0.36f, 0.36f);
						}
						else if (this.ColliderExist(originalPos.x + 64f, originalPos.y, objectName) && this.ColliderExist(originalPos.x, originalPos.y + 64f, objectName))
						{
							this.curColliderOffset = new Vector2(0f, 0.12f);
							this.curColliderSize = new Vector2(0.36f, 0.32f);
						}
						else if (this.ColliderExist(originalPos.x - 64f, originalPos.y, objectName) && this.ColliderExist(originalPos.x, originalPos.y + 64f, objectName))
						{
							this.curColliderOffset = new Vector2(0f, 0.12f);
							this.curColliderSize = new Vector2(0.36f, 0.32f);
						}
						else if (this.ColliderExist(originalPos.x + 64f, originalPos.y, objectName))
						{
							this.curColliderOffset = new Vector2(0f, 0.02f);
							this.curColliderSize = new Vector2(0.64f, 0.12f);
							if (this.WallColliderExist(originalPosReal.x - 0.64f, originalPosReal.y))
							{
								zero = new Vector2(-0.06f, 0f);
							}
						}
						else if (this.ColliderExist(originalPos.x - 64f, originalPos.y, objectName))
						{
							this.curColliderOffset = new Vector2(0f, 0.02f);
							this.curColliderSize = new Vector2(0.64f, 0.12f);
							if (this.WallColliderExist(originalPosReal.x + 0.64f, originalPosReal.y))
							{
								zero = new Vector2(0.06f, 0f);
							}
						}
						else if (this.ColliderExist(originalPos.x, originalPos.y + 64f, objectName))
						{
							this.curColliderOffset = new Vector2(0f, 0.12f);
							this.curColliderSize = new Vector2(0.36f, 0.32f);
							if (this.WallColliderExist(originalPosReal.x, originalPosReal.y - 0.64f))
							{
								this.curColliderOffset = new Vector2(0f, 0f);
								this.curColliderSize = new Vector2(0.36f, 0.64f);
							}
						}
						else if (this.ColliderExist(originalPos.x, originalPos.y - 64f, objectName))
						{
							this.curColliderOffset = new Vector2(0f, -0.1f);
							this.curColliderSize = new Vector2(0.36f, 0.36f);
							if (this.WallColliderExist(originalPosReal.x, originalPosReal.y + 0.64f))
							{
								zero = new Vector2(0f, 0.06f);
								this.curColliderOffset = new Vector2(0f, 0f);
								this.curColliderSize = new Vector2(0.36f, 0.64f);
							}
						}
					}
				}
			}
			else if (objectName == "BarbedWire")
			{
				if (this.ColliderExistPos(originalPos.x, originalPos.y + 1f, objectName) || this.ColliderExistPos(originalPos.x, originalPos.y - 1f, objectName))
				{
					zero = new Vector2(0f, 0.24f);
					this.curColliderSize = new Vector2(0.24f, 0.64f);
				}
				else if (this.WallColliderExist(originalPosReal.x, originalPosReal.y + 0.64f) || this.WallColliderExist(originalPosReal.x, originalPosReal.y - 0.64f))
				{
					zero = new Vector2(0f, 0.24f);
					this.curColliderSize = new Vector2(0.24f, 0.64f);
				}
			}
		}
		if (this.objectVarDic[objectName].moveUpSlightly)
		{
			zero = new Vector2(zero.x, zero.y + 0.08f);
		}
		return zero;
	}
}
