using System;
using System.Collections.Generic;
using UnityEngine;

public class Toilet : ObjectReal
{
	public void SetVars()
	{
		base.noLight = true;
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.damageThreshold = 15;
		this.pickUppable = true;
		this.customShadow = true;
		if (this.gc.levelType == "HomeBase")
		{
			base.interactable = false;
		}
		this.itemObjectStatusEffect = "Poisoned";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		base.ShowObjectButtons();
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		bool flag = false;
		if (this.gc.levelType != "HomeBase")
		{
			if ((this.interactingAgent.statusEffects.hasTrait("Diminutive") || this.interactingAgent.statusEffects.hasStatusEffect("Shrunk")) && !this.interactingAgent.statusEffects.hasStatusEffect("Giant"))
			{
				this.buttons.Add("FlushYourself");
				flag = true;
			}
			if (this.hasPurgeStatusEffects())
			{
				this.buttons.Add("PurgeStatusEffects");
				flag = true;
			}
		}
		if (!flag)
		{
			this.interactingAgent.SayDialogue("ToiletWontGo");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "FlushYourself")
			{
				this.FlushYourself();
				return;
			}
			if (buttonText == "PurgeStatusEffects")
			{
				this.PurgeStatusEffects();
				return;
			}
		}
		base.StopInteraction();
	}

	public void PurgeStatusEffects()
	{
		int num = 0;
		bool flag;
		do
		{
			flag = false;
			num++;
			for (int i = 0; i < this.interactingAgent.statusEffects.StatusEffectList.Count; i++)
			{
				StatusEffect statusEffect = this.interactingAgent.statusEffects.StatusEffectList[i];
				if (this.isStatusEffectPurgeable(statusEffect.statusEffectName))
				{
					this.interactingAgent.statusEffects.RemoveStatusEffect(statusEffect.statusEffectName);
					flag = true;
				}
			}
		}
		while (flag && num < 100);
		this.gc.audioHandler.Play(this, "ToiletPurge");
		base.StopInteraction();
	}

	public bool hasPurgeStatusEffects()
	{
		for (int i = 0; i < this.interactingAgent.statusEffects.StatusEffectList.Count; i++)
		{
			StatusEffect statusEffect = this.interactingAgent.statusEffects.StatusEffectList[i];
			if (this.isStatusEffectPurgeable(statusEffect.statusEffectName))
			{
				return true;
			}
		}
		return false;
	}

	public bool isStatusEffectPurgeable(string statusEffectName)
	{
		return statusEffectName != "Withdrawal" && statusEffectName != "FeelingGood" && statusEffectName != "WerwolfEffect" && statusEffectName != "InDebt" && statusEffectName != "InDebt2" && statusEffectName != "InDebt3" && statusEffectName != "ExtraLife" && statusEffectName != "AboveTheLaw" && statusEffectName != "ResistDamageSmall" && statusEffectName != "StrengthSmall" && statusEffectName != "ResistBullets" && statusEffectName != "ResistFire" && statusEffectName != "ResistGas" && statusEffectName != "Revenue" && statusEffectName != "OweCops1" && statusEffectName != "OweCops2" && statusEffectName != "DeliverPackage" && statusEffectName != "ChargeLevel1" && statusEffectName != "ChargeLevel2" && statusEffectName != "ChargeLevel3" && statusEffectName != "ChargeLevel4";
	}

	public void FlushYourself()
	{
		if ((this.interactingAgent.statusEffects.hasTrait("Diminutive") || this.interactingAgent.statusEffects.hasStatusEffect("Shrunk")) && !this.interactingAgent.statusEffects.hasStatusEffect("Giant"))
		{
			List<ObjectReal> list = new List<ObjectReal>();
			float num = 0f;
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.objectName == "Toilet" && objectReal != this && !objectReal.destroyed && objectReal.startingChunk != base.startingChunk)
				{
					list.Add(objectReal);
					float num2 = Vector2.Distance(this.tr.position, objectReal.tr.position);
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			if (list.Count == 0)
			{
				for (int j = 0; j < this.gc.objectRealList.Count; j++)
				{
					ObjectReal objectReal2 = this.gc.objectRealList[j];
					if (objectReal2.objectName == "Toilet" && objectReal2 != this && !objectReal2.destroyed)
					{
						list.Add(objectReal2);
						float num3 = Vector2.Distance(this.tr.position, objectReal2.tr.position);
						if (num3 > num)
						{
							num = num3;
						}
					}
				}
			}
			ObjectReal objectReal3;
			if (list.Count > 0)
			{
				objectReal3 = list[global::UnityEngine.Random.Range(0, list.Count)];
			}
			else
			{
				objectReal3 = this;
			}
			Vector3 zero = Vector3.zero;
			string direction = objectReal3.direction;
			if (direction != null)
			{
				if (!(direction == "N"))
				{
					if (!(direction == "S"))
					{
						if (!(direction == "E"))
						{
							if (direction == "W")
							{
								zero = new Vector3(objectReal3.tr.position.x - 0.32f, objectReal3.tr.position.y, objectReal3.tr.position.z);
							}
						}
						else
						{
							zero = new Vector3(objectReal3.tr.position.x + 0.32f, objectReal3.tr.position.y, objectReal3.tr.position.z);
						}
					}
					else
					{
						zero = new Vector3(objectReal3.tr.position.x, objectReal3.tr.position.y - 0.32f, objectReal3.tr.position.z);
					}
				}
				else
				{
					zero = new Vector3(objectReal3.tr.position.x, objectReal3.tr.position.y + 0.32f, objectReal3.tr.position.z);
				}
			}
			this.gc.audioHandler.Play(this, "ToiletTeleportIn");
			this.interactingAgent.toiletTeleporting = true;
			this.interactingAgent.Teleport(zero);
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying)
		{
			if (this.gc.serverPlayer && !this.spawnedExplosion)
			{
				this.spawnedExplosion = true;
				Vector3 position = this.tr.position;
				if (base.direction == "S")
				{
					position = new Vector3(this.tr.position.x, this.tr.position.y - 0.08f, this.tr.position.z);
				}
				this.gc.spawnerMain.SpawnExplosion(damagerObject, position, "Water", false, -1, false, base.FindMustSpawnExplosionOnClients(damagerObject));
			}
			base.DestroyMe(damagerObject);
		}
	}
}
