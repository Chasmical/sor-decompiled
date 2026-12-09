using System;
using System.Collections.Generic;
using UnityEngine;

namespace Google2u
{
	public class AgentNameDB : Google2uComponentBase, IGoogle2uDB
	{
		public string[] rowNames = new string[]
		{
			"Playerr", "Actor", "Alien", "Artist", "Assassin", "Athlete", "Bartender", "Bouncer", "Businessman", "Cannibal",
			"Caveman", "Celebrity", "Comedian", "Cop", "Cop2", "Cowboy", "Cultist", "Doctor", "DrugDealer", "Farmer",
			"Firefighter", "Gangbanger", "GangbangerB", "Genie", "Ghost", "Gorilla", "Guard", "Hacker", "Hobo", "Hologram",
			"Janitor", "Judge", "Lawyer", "Magician", "Mobster", "Mortician", "Musician", "Necromancer", "OfficeDrone", "Pirate",
			"Politician", "Priest", "Reporter", "ResistanceLeader", "Robot", "Scientist", "ShapeShifter", "Shopkeeper", "Slave", "FormerSlave",
			"SecretAgent", "Slavemaster", "Soldier", "Spy", "Thief", "Vampire", "Vigilante", "Werewolf", "WerewolfB", "Worker",
			"Wrestler", "Zombie", "Mafia", "UpperCruster", "Slave_Chinese", "FormerSlave_Chinese", "Slavemaster_Chinese", "Cop_Chinese", "Cop2_Chinese", "Cannibal_Chinese",
			"Zombie_Chinese", "Gangbanger_Chinese", "GangbangerB_Chinese", "DrugDealer_Chinese", "Clerk", "CopBot", "Nature", "Self", "ButlerBot", "Mayor",
			"Guard2", "Dealer", "Gangbanger_N", "GangbangerB_N", "RobotPlayer", "CopBot_Chinese", "NEEDSTRANSLATION", "Courier", "MechEmpty", "MechFilled",
			"MechPilot", "Demolitionist", "BlueCollars", "BusinessOwners", "Creatures", "Entertainers", "Fighters", "GangbangerType", "GuardType", "SlumsAgent",
			"ParkAgent", "ParkHomeAgent", "UptownHomeAgent", "CaveAgent", "DowntownAgent", "UptownAgent", "HideoutAgent", "HideoutAgentIndustrial", "Hooligans", "HooligansNoGangbangers",
			"LawWorkers", "LabSpecimens", "WhiteCollars", "Kidnapped", "ArenaBattler", "PlayerChooses", "None", "WallSpawnSometimes", "testagent"
		};

		public List<AgentNameDBRow> Rows = new List<AgentNameDBRow>();

		public override void AddRowGeneric(List<string> input)
		{
			this.Rows.Add(new AgentNameDBRow(input[0], input[1], input[2], input[3], input[4], input[5], input[6], input[7], input[8], input[9]));
		}

		public override void Clear()
		{
			this.Rows.Clear();
		}

		public IGoogle2uRow GetGenRow(string in_RowString)
		{
			IGoogle2uRow google2uRow = null;
			try
			{
				google2uRow = this.Rows[(int)Enum.Parse(typeof(AgentNameDB.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return google2uRow;
		}

		public IGoogle2uRow GetGenRow(AgentNameDB.rowIds in_RowID)
		{
			IGoogle2uRow google2uRow = null;
			try
			{
				google2uRow = this.Rows[(int)in_RowID];
			}
			catch (KeyNotFoundException ex)
			{
				Debug.LogError(in_RowID + " not found: " + ex.Message);
			}
			return google2uRow;
		}

		public AgentNameDBRow GetRow(AgentNameDB.rowIds in_RowID)
		{
			AgentNameDBRow agentNameDBRow = null;
			try
			{
				agentNameDBRow = this.Rows[(int)in_RowID];
			}
			catch (KeyNotFoundException ex)
			{
				Debug.LogError(in_RowID + " not found: " + ex.Message);
			}
			return agentNameDBRow;
		}

		public AgentNameDBRow GetRow(string in_RowString)
		{
			AgentNameDBRow agentNameDBRow = null;
			try
			{
				agentNameDBRow = this.Rows[(int)Enum.Parse(typeof(AgentNameDB.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return agentNameDBRow;
		}

		public enum rowIds
		{
			Playerr,
			Actor,
			Alien,
			Artist,
			Assassin,
			Athlete,
			Bartender,
			Bouncer,
			Businessman,
			Cannibal,
			Caveman,
			Celebrity,
			Comedian,
			Cop,
			Cop2,
			Cowboy,
			Cultist,
			Doctor,
			DrugDealer,
			Farmer,
			Firefighter,
			Gangbanger,
			GangbangerB,
			Genie,
			Ghost,
			Gorilla,
			Guard,
			Hacker,
			Hobo,
			Hologram,
			Janitor,
			Judge,
			Lawyer,
			Magician,
			Mobster,
			Mortician,
			Musician,
			Necromancer,
			OfficeDrone,
			Pirate,
			Politician,
			Priest,
			Reporter,
			ResistanceLeader,
			Robot,
			Scientist,
			ShapeShifter,
			Shopkeeper,
			Slave,
			FormerSlave,
			SecretAgent,
			Slavemaster,
			Soldier,
			Spy,
			Thief,
			Vampire,
			Vigilante,
			Werewolf,
			WerewolfB,
			Worker,
			Wrestler,
			Zombie,
			Mafia,
			UpperCruster,
			Slave_Chinese,
			FormerSlave_Chinese,
			Slavemaster_Chinese,
			Cop_Chinese,
			Cop2_Chinese,
			Cannibal_Chinese,
			Zombie_Chinese,
			Gangbanger_Chinese,
			GangbangerB_Chinese,
			DrugDealer_Chinese,
			Clerk,
			CopBot,
			Nature,
			Self,
			ButlerBot,
			Mayor,
			Guard2,
			Dealer,
			Gangbanger_N,
			GangbangerB_N,
			RobotPlayer,
			CopBot_Chinese,
			NEEDSTRANSLATION,
			Courier,
			MechEmpty,
			MechFilled,
			MechPilot,
			Demolitionist,
			BlueCollars,
			BusinessOwners,
			Creatures,
			Entertainers,
			Fighters,
			GangbangerType,
			GuardType,
			SlumsAgent,
			ParkAgent,
			ParkHomeAgent,
			UptownHomeAgent,
			CaveAgent,
			DowntownAgent,
			UptownAgent,
			HideoutAgent,
			HideoutAgentIndustrial,
			Hooligans,
			HooligansNoGangbangers,
			LawWorkers,
			LabSpecimens,
			WhiteCollars,
			Kidnapped,
			ArenaBattler,
			PlayerChooses,
			None,
			WallSpawnSometimes,
			testagent
		}
	}
}
