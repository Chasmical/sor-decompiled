using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WeaponSelectImage : MonoBehaviour, IComparable<WeaponSelectImage>
{
	public GameController gc;

	public Transform tr;

	public GameObject go;

	public Agent agent;

	public Image image;

	public Text myText;

	public InvItem item;

	public Transform parentTr;

	public CanvasGroup canvasGroup;

	public CanvasGroup parentCanvasGroup;

	public GameObject worldSpaceGUIP;

	public float offsetX;

	public int curPos;

	public static int weaponSelectNumTotal;

	public int weaponSelectNum;

	public bool isActive;

	public float timeLeft;

	public float defaultTime;

	public float timeActive;

	private bool realStarted;

	private void Start()
	{
		this.gc = GameController.gameController;
		base.StartCoroutine(this.YieldUntilMultStart());
	}

	private IEnumerator YieldUntilMultStart()
	{
		while (!this.gc.gameEventsStarted)
		{
			yield return null;
		}
		this.RealStart();
		yield break;
	}

	public void RealStart()
	{
		this.realStarted = true;
		this.tr = base.transform;
		this.go = base.gameObject;
		this.image = base.GetComponent<Image>();
		this.gc.weaponSelectImageList.Add(this);
		this.myText = base.GetComponentInChildren<Text>();
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.parentTr = this.tr.parent.transform;
		this.parentCanvasGroup = this.parentTr.GetComponent<CanvasGroup>();
		this.parentCanvasGroup.alpha = 0f;
		this.worldSpaceGUIP = this.tr.parent.transform.parent.transform.parent.gameObject;
		if (base.name == "WeaponSelectImage1")
		{
			this.weaponSelectNum = 0;
		}
		if (base.name == "WeaponSelectImage2")
		{
			this.weaponSelectNum = 1;
		}
		if (base.name == "WeaponSelectImage3")
		{
			this.weaponSelectNum = 2;
		}
		if (base.name == "WeaponSelectImage4")
		{
			this.weaponSelectNum = 3;
		}
		if (base.name == "WeaponSelectImage5")
		{
			this.weaponSelectNum = 4;
		}
		if (base.name == "WeaponSelectImage6")
		{
			this.weaponSelectNum = 5;
		}
		if (base.name == "WeaponSelectImage7")
		{
			this.weaponSelectNum = 6;
		}
		if (base.name == "WeaponSelectImage8")
		{
			this.weaponSelectNum = 7;
		}
		if (base.name == "WeaponSelectImage9")
		{
			this.weaponSelectNum = 8;
		}
		this.curPos = this.weaponSelectNum - 3;
		WeaponSelectImage.weaponSelectNumTotal++;
	}

	public int CompareTo(WeaponSelectImage myWSL)
	{
		if (this.curPos > myWSL.curPos)
		{
			return 1;
		}
		if (this.curPos < myWSL.curPos)
		{
			return -1;
		}
		return 0;
	}

	public void SwitchImage()
	{
		this.image.sprite = this.item.itemIcon;
	}

	public void SelectUp()
	{
		if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode || !this.gc.sessionDataBig.slowMotionMenus)
		{
			this.defaultTime = 0.8f;
		}
		else
		{
			this.defaultTime = 0.16000001f;
		}
		this.timeLeft = this.defaultTime;
		this.SlowTime();
		this.isActive = true;
		if (this.curPos == 4)
		{
			this.curPos = -4;
			this.tr.localPosition = new Vector3(this.GetCorrectXPos(), 1.48f, 0f);
			return;
		}
		this.curPos++;
	}

	public void SelectDown()
	{
		if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode || !this.gc.sessionDataBig.slowMotionMenus)
		{
			this.defaultTime = 0.8f;
		}
		else
		{
			this.defaultTime = 0.16000001f;
		}
		this.timeLeft = this.defaultTime;
		this.SlowTime();
		this.isActive = true;
		if (this.curPos == -4)
		{
			this.curPos = 4;
			this.tr.localPosition = new Vector3(this.GetCorrectXPos(), 1.48f, 0f);
			return;
		}
		this.curPos--;
	}

	public void SlowTime()
	{
		if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode && this.gc.sessionDataBig.slowMotionMenus)
		{
			this.gc.mainTimeScale = 0.2f;
		}
	}

	public void SpeedUpTime()
	{
		if (this.agent.mainGUI.CanSpeedUpSpecialCase())
		{
			this.gc.mainTimeScale = this.gc.selectedTimeScale;
		}
	}

	public float GetCorrectXPos()
	{
		return (float)this.curPos * 80f;
	}

	public void LateUpdateWeaponSelectImage()
	{
		if (!this.gc.gameEventsStarted || !this.realStarted || !this.gc.loadComplete)
		{
			return;
		}
		if (this.weaponSelectNum == 0)
		{
			this.parentTr.position = new Vector3(this.agent.tr.position.x, this.agent.tr.position.y + 1.48f + (this.agent.agentSpriteTransform.localScale.x / 1.6f - 0.625f), this.agent.tr.position.z);
		}
	}

	public void UpdateWeaponSelectImage()
	{
		if (!this.gc.gameEventsStarted || !this.realStarted)
		{
			return;
		}
		if (this.parentCanvasGroup.alpha == 0f && !this.isActive && this.timeActive > 2f)
		{
			return;
		}
		if (!this.realStarted)
		{
			this.RealStart();
		}
		if (Time.timeScale != 0f && this.gc.gameEventsStarted && this.realStarted)
		{
			this.offsetX = Mathf.Lerp(this.tr.localPosition.x, this.GetCorrectXPos(), 0.2f * (Time.deltaTime * 1f / Time.timeScale) * 60f);
			Vector3 zero = Vector3.zero;
			zero = new Vector3(this.offsetX, 0.8f, this.agent.tr.position.z);
			this.tr.localPosition = zero;
			float num;
			if (this.agent.inventory.weaponList.Count == 1)
			{
				num = 0.015f;
			}
			else if (this.agent.inventory.weaponList.Count < 4)
			{
				num = 0.007f;
			}
			else if (this.agent.inventory.weaponList.Count >= 4 && this.agent.inventory.weaponList.Count <= 5)
			{
				num = 0.0045f;
			}
			else
			{
				num = 0.00375f;
			}
			this.canvasGroup.alpha = 1f - Mathf.Abs(this.tr.localPosition.x) * num;
			if (this.isActive && this.item != null)
			{
				if (this.item.noCountText)
				{
					this.myText.text = "";
				}
				else if (this.item.rechargeAmount > 0)
				{
					if (this.item.invItemCount == this.item.rechargeAmount)
					{
						this.myText.text = (this.item.rechargeAmount - 1).ToString() ?? "";
						this.myText.color = Color.red;
					}
					else if (this.item.invItemCount != 1)
					{
						this.myText.text = (this.item.invItemCount - 1).ToString();
						this.myText.color = Color.red;
					}
					else
					{
						this.myText.text = "";
					}
				}
				else
				{
					this.myText.text = this.item.invItemCount.ToString();
					this.myText.color = Color.white;
				}
			}
			if (this.weaponSelectNum == 0)
			{
				if (this.timeLeft > 0f)
				{
					this.timeLeft -= Time.deltaTime;
					if (this.agent.dead)
					{
						this.timeLeft = 0f;
					}
					if (this.timeLeft <= 0f && this.isActive)
					{
						this.isActive = false;
						this.SpeedUpTime();
					}
				}
				if (!this.isActive)
				{
					if (this.parentCanvasGroup.alpha > 0f)
					{
						this.parentCanvasGroup.alpha -= 0.15f * Time.unscaledDeltaTime * 60f;
					}
					if (this.parentCanvasGroup.alpha <= 0f)
					{
						this.parentCanvasGroup.alpha = 0f;
						for (int i = 0; i < this.gc.weaponSelectImageList.Count; i++)
						{
							this.gc.weaponSelectImageList[i].isActive = false;
						}
					}
				}
				else
				{
					if (this.parentCanvasGroup.alpha < 1f)
					{
						this.parentCanvasGroup.alpha += 0.25f * Time.unscaledDeltaTime * 60f;
					}
					if (this.parentCanvasGroup.alpha > 1f)
					{
						this.parentCanvasGroup.alpha = 1f;
					}
				}
			}
			this.timeActive += Time.timeScale;
		}
	}
}
