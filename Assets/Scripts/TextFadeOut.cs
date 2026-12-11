using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextFadeOut : MonoBehaviour
{
	public float fadeTime;

	private Text text;
	float aValue;

	private void Awake()
	{
		text = GetComponent<Text>();
	}

	public void Blink()
    {
		aValue = 1;
	}

	private void Update()
	{
		if (aValue > 0)
		{
			if (aValue < 0)
				aValue = 0;

			text.color = new Color(text.color.r, text.color.g, text.color.b, aValue);

			aValue -= Time.deltaTime / fadeTime;
		}
	}
}
