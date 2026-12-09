using System;
using System.Collections;
using System.Text;
using AlienFXManagedWrapper;
using UnityEngine;

public class AlienFX : MonoBehaviour
{
	private GameController gc;

	public bool initializedAlienFX;

	private ILightFXController lightFX = new LightFXController();

	private bool importantEffect;

	private string lightSetting;

	private void Start()
	{
		this.gc = GameController.gameController;
		if (!this.gc.consoleVersion)
		{
			this.InitializeAlienFX();
			this.ReturnToNormal();
		}
	}

	public void InitializeAlienFX()
	{
		if (!this.initializedAlienFX && this.lightFX.LFX_Initialize() == LFX_Result.LFX_Success)
		{
			this.initializedAlienFX = true;
			this.lightFX.LFX_Reset();
		}
	}

	public void ReleaseAlienFX()
	{
		if (this.initializedAlienFX)
		{
			this.lightFX.LFX_Release();
		}
	}

	public bool CanDoEffect(Agent agent)
	{
		if (agent == null)
		{
			return this.gc.sessionDataBig.alienFXEnabled && this.initializedAlienFX;
		}
		return agent.isPlayer == 1 && this.gc.sessionDataBig.alienFXEnabled && this.initializedAlienFX;
	}

	public void ChangeColor(string colorName)
	{
		uint num = 0U;
		if (colorName != null)
		{
			uint num2 = <PrivateImplementationDetails>.ComputeStringHash(colorName);
			if (num2 <= 1827351814U)
			{
				if (num2 <= 231126186U)
				{
					if (num2 != 230280254U)
					{
						if (num2 == 231126186U)
						{
							if (colorName == "Off")
							{
								num = 12517631U;
							}
						}
					}
					else if (colorName == "Pulse")
					{
						if (this.lightSetting == "High")
						{
							num = 4278190304U;
						}
						else
						{
							num = 4278190272U;
						}
					}
				}
				else if (num2 != 1490954098U)
				{
					if (num2 == 1827351814U)
					{
						if (colorName == "White")
						{
							num = uint.MaxValue;
						}
					}
				}
				else if (colorName == "Normal")
				{
					num = 4278190207U;
				}
			}
			else if (num2 <= 2840840028U)
			{
				if (num2 != 2743015548U)
				{
					if (num2 == 2840840028U)
					{
						if (colorName == "Green")
						{
							num = 4278255360U;
						}
					}
				}
				else if (colorName == "Red")
				{
					num = 4294901760U;
				}
			}
			else if (num2 != 3654151273U)
			{
				if (num2 == 3923582957U)
				{
					if (colorName == "Blue")
					{
						num = 4278190335U;
					}
				}
			}
			else if (colorName == "Yellow")
			{
				num = 4286545920U;
			}
		}
		this.lightFX.LFX_Light(LFX_Position.LFX_All, num);
		this.lightFX.LFX_Update();
	}

	private IEnumerator PulseAndFade()
	{
		this.ChangeColor("Pulse");
		uint myColor = 4278190273U;
		int myVal = 193;
		while (myVal > 127)
		{
			myColor = (uint)(myVal | -16777216);
			this.lightFX.LFX_Light(LFX_Position.LFX_All, myColor);
			this.lightFX.LFX_Update();
			myVal -= 4;
			yield return new WaitForFixedUpdate();
		}
		this.lightFX.LFX_Light(LFX_Position.LFX_All, myColor);
		this.lightFX.LFX_Update();
		yield break;
	}

	public void ReturnToNormal()
	{
		if (this.initializedAlienFX)
		{
			this.ChangeColor("Normal");
		}
	}

	public void PlayerHitEnemy(Agent agent)
	{
		if (this.CanDoEffect(agent) && !this.importantEffect)
		{
			base.StartCoroutine(this.PlayerHitEnemy2());
		}
	}

	private IEnumerator PlayerHitEnemy2()
	{
		this.ChangeColor("Pulse");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Normal");
		yield break;
	}

	public void PlayerHurt(Agent agent)
	{
		if (this.CanDoEffect(agent) && !this.importantEffect)
		{
			base.StartCoroutine(this.EnemyHitPlayer2());
		}
	}

	private IEnumerator EnemyHitPlayer2()
	{
		this.ChangeColor("Pulse");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Normal");
		yield break;
	}

	public void BlockAttack(Agent agent)
	{
		if (this.CanDoEffect(agent) && !this.importantEffect)
		{
			base.StartCoroutine(this.BlockAttack2());
		}
	}

	private IEnumerator BlockAttack2()
	{
		this.ChangeColor("Pulse");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Normal");
		yield break;
	}

	public void HitObject(Agent agent)
	{
		if (this.CanDoEffect(agent) && !this.importantEffect)
		{
			base.StartCoroutine(this.HitObject2());
		}
	}

	private IEnumerator HitObject2()
	{
		this.ChangeColor("Pulse");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Normal");
		yield break;
	}

	public void FireGun(Agent agent)
	{
		if (this.CanDoEffect(agent) && !this.importantEffect)
		{
			base.StartCoroutine(this.FireGun2());
		}
	}

	private IEnumerator FireGun2()
	{
		this.ChangeColor("Pulse");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Normal");
		yield break;
	}

	public void ExplosionHit(Agent agent)
	{
		if (this.CanDoEffect(agent) && !this.importantEffect)
		{
			base.StartCoroutine(this.ExplosionHit2());
		}
	}

	private IEnumerator ExplosionHit2()
	{
		this.ChangeColor("Pulse");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Normal");
		yield break;
	}

	public void GainHealth(Agent agent)
	{
		if (this.CanDoEffect(agent) && !this.importantEffect)
		{
			base.StartCoroutine(this.GainHealth2());
		}
	}

	private IEnumerator GainHealth2()
	{
		this.ChangeColor("Pulse");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Normal");
		yield break;
	}

	public void Death()
	{
		if (this.CanDoEffect(null))
		{
			this.ChangeColor("Red");
		}
	}

	private IEnumerator Death2()
	{
		this.importantEffect = true;
		yield return new WaitForSecondsRealtime(0.1f);
		this.importantEffect = false;
		yield break;
	}

	public void GainLevel()
	{
		if (this.CanDoEffect(null))
		{
			base.StartCoroutine(this.GainLevel2());
		}
	}

	private IEnumerator GainLevel2()
	{
		this.importantEffect = true;
		this.ChangeColor("Yellow");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Off");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Yellow");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Off");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Yellow");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Off");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Yellow");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Off");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Yellow");
		yield return new WaitForSecondsRealtime(0.05f);
		this.ChangeColor("Off");
		yield return new WaitForSecondsRealtime(0.05f);
		this.importantEffect = false;
		yield break;
	}

	public void TestAlienFX()
	{
		if (this.initializedAlienFX)
		{
			uint num;
			this.lightFX.LFX_GetNumDevices(out num);
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				StringBuilder stringBuilder = new StringBuilder(255);
				LFX_DeviceType lfx_DeviceType;
				this.lightFX.LFX_GetDeviceDescription(num2, stringBuilder, 255, out lfx_DeviceType);
				uint num3;
				this.lightFX.LFX_GetNumLights(num2, out num3);
				Console.WriteLine("Device Index: {0}, Description: {1}, Type: {2}, Lights: {3}", new object[] { num2, stringBuilder, lfx_DeviceType, num3 });
				LFX_ColorStruct lfx_ColorStruct = default(LFX_ColorStruct);
				LFX_ColorStruct lfx_ColorStruct2 = default(LFX_ColorStruct);
				lfx_ColorStruct2.brightness = byte.MaxValue;
				lfx_ColorStruct2.green = byte.MaxValue;
				lfx_ColorStruct2 = default(LFX_ColorStruct);
				lfx_ColorStruct2.brightness = byte.MaxValue;
				lfx_ColorStruct2.red = byte.MaxValue;
				lfx_ColorStruct2 = default(LFX_ColorStruct);
				lfx_ColorStruct2.brightness = byte.MaxValue;
				lfx_ColorStruct2.blue = byte.MaxValue;
				Debug.Log(lfx_ColorStruct.blue.ToString() + " - " + lfx_ColorStruct.red.ToString());
				uint maxValue = uint.MaxValue;
				this.lightFX.LFX_Light(LFX_Position.LFX_All, maxValue);
				this.lightFX.LFX_Update();
			}
		}
		Console.WriteLine("Press ENTER key to finish ...");
		Console.ReadLine();
		this.lightFX.LFX_Release();
	}
}
