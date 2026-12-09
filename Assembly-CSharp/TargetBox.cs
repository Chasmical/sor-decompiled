using System;
using System.Collections.Generic;
using UnityEngine;

public class TargetBox : MonoBehaviour
{
	public Transform tr;

	public TargetImage targetImage;

	public ObjectSprite curObjectSprite;

	public List<PlayfieldObject> overObjects = new List<PlayfieldObject>();

	private void Start()
	{
		this.tr = base.transform;
		this.targetImage = base.GetComponent<TargetImage>();
	}

	public void SwitchSprite()
	{
		if (this.curObjectSprite != null)
		{
			if (this.curObjectSprite.CompareTag("ObjectRealSprite"))
			{
				this.curObjectSprite.targetOver[this.targetImage.agent.isPlayer - 1] = false;
				this.curObjectSprite.MouseOrTargetExit(this.targetImage.agent);
			}
			else if (this.curObjectSprite.CompareTag("ItemImage"))
			{
				this.curObjectSprite.targetOver[this.targetImage.agent.isPlayer - 1] = false;
				this.curObjectSprite.MouseOrTargetExit(this.targetImage.agent);
			}
			else if (this.curObjectSprite.CompareTag("AgentSprite"))
			{
				this.curObjectSprite.targetOver[this.targetImage.agent.isPlayer - 1] = false;
				this.curObjectSprite.MouseExitAgent(this.targetImage.agent);
			}
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.CollectSprites(other, false);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		this.CollectSprites(other, true);
	}

	public void CollectSprites(Collider2D other, bool staying)
	{
		if (other.CompareTag("ObjectRealSprite"))
		{
			ObjectSprite component = other.GetComponent<ObjectSprite>();
			ObjectReal objectReal = component.objectReal;
			if (!objectReal.notRealObject && objectReal.mouseable && (float)this.targetImage.alphaVal > 50f)
			{
				this.overObjects.Add(objectReal);
			}
		}
		else if (other.CompareTag("ItemImage"))
		{
			ObjectSprite component2 = other.GetComponent<ObjectSprite>();
			Item item = component2.item;
			if (item.mouseable && (float)this.targetImage.alphaVal > 50f)
			{
				this.overObjects.Add(item);
			}
		}
		else if (other.CompareTag("AgentSprite"))
		{
			ObjectSprite objectSprite = other.GetComponent<AgentColliderBox>().objectSprite;
			if (this.targetImage.agent != null && objectSprite != this.targetImage.agent.objectSprite && (float)this.targetImage.alphaVal > 50f)
			{
				this.overObjects.Add(objectSprite.agent);
			}
		}
	}

	public void TriggerSprite()
	{
		if ((this.overObjects.Count > 0 || this.targetImage.agent.target.playfieldObject != null) && !this.targetImage.agent.statusEffects.justRevived)
		{
			float num = 100000f;
			PlayfieldObject playfieldObject = null;
			if (this.targetImage.agent.target.playfieldObject != null)
			{
				playfieldObject = this.targetImage.agent.target.playfieldObject;
			}
			else
			{
				for (int i = 0; i < this.overObjects.Count; i++)
				{
					float num2 = Vector2.Distance(this.tr.position, this.overObjects[i].tr.position);
					if (num2 < num)
					{
						num = num2;
						playfieldObject = this.overObjects[i];
					}
				}
			}
			if (playfieldObject.playfieldObjectType == "ObjectReal")
			{
				ObjectSprite objectSprite = playfieldObject.objectSprite;
				if (objectSprite != this.curObjectSprite)
				{
					this.SwitchSprite();
				}
				this.curObjectSprite = objectSprite;
				this.targetImage.agent.target.playfieldObject = playfieldObject;
				objectSprite.targetOver[this.targetImage.agent.isPlayer - 1] = true;
				objectSprite.MouseOrTargetOver(this.targetImage.agent);
			}
			else if (playfieldObject.playfieldObjectType == "Item")
			{
				ObjectSprite objectSprite2 = playfieldObject.objectSprite;
				if (objectSprite2 != this.curObjectSprite)
				{
					this.SwitchSprite();
				}
				this.curObjectSprite = objectSprite2;
				this.targetImage.agent.target.playfieldObject = playfieldObject;
				objectSprite2.targetOver[this.targetImage.agent.isPlayer - 1] = true;
				objectSprite2.MouseOrTargetOver(this.targetImage.agent);
			}
			else if (playfieldObject.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)playfieldObject;
				if (!agent.objectAgent)
				{
					ObjectSprite objectSprite3 = playfieldObject.objectSprite;
					if (objectSprite3 != this.curObjectSprite)
					{
						this.SwitchSprite();
					}
					this.curObjectSprite = objectSprite3;
					this.targetImage.agent.target.playfieldObject = playfieldObject;
					objectSprite3.targetOver[this.targetImage.agent.isPlayer - 1] = true;
					objectSprite3.MouseOverAgent(this.targetImage.agent);
				}
			}
		}
		else
		{
			this.targetImage.agent.target.playfieldObject = null;
		}
		this.overObjects.Clear();
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.CompareTag("ObjectRealSprite"))
		{
			ObjectSprite component = other.GetComponent<ObjectSprite>();
			if (component == this.curObjectSprite)
			{
				component.targetOver[this.targetImage.agent.isPlayer - 1] = false;
				component.MouseOrTargetExit(this.targetImage.agent);
				if (this.curObjectSprite == component)
				{
					this.curObjectSprite = null;
					this.targetImage.agent.target.playfieldObject = null;
				}
			}
		}
		else if (other.CompareTag("ItemImage"))
		{
			ObjectSprite component2 = other.GetComponent<ObjectSprite>();
			if (component2 == this.curObjectSprite)
			{
				component2.targetOver[this.targetImage.agent.isPlayer - 1] = false;
				component2.MouseOrTargetExit(this.targetImage.agent);
				if (this.curObjectSprite == component2)
				{
					this.curObjectSprite = null;
					this.targetImage.agent.target.playfieldObject = null;
				}
			}
		}
		else if (other.CompareTag("AgentSprite"))
		{
			ObjectSprite objectSprite = other.GetComponent<AgentColliderBox>().objectSprite;
			if (objectSprite == this.curObjectSprite)
			{
				objectSprite.targetOver[this.targetImage.agent.isPlayer - 1] = false;
				objectSprite.MouseExitAgent(this.targetImage.agent);
				if (this.curObjectSprite == objectSprite)
				{
					this.curObjectSprite = null;
					this.targetImage.agent.target.playfieldObject = null;
				}
			}
		}
	}

	private void Update()
	{
		if (this.targetImage.agent != null)
		{
			this.TriggerSprite();
		}
		if ((float)this.targetImage.alphaVal <= 50f && this.curObjectSprite != null)
		{
			this.SwitchSprite();
		}
	}
}
