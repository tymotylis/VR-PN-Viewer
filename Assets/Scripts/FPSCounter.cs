using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FPSCounter : MonoBehaviour
{
	public float UpdateTime;

	Text text;
	float timeCounter;
	float frameCounter;

    void Start()
    {
		text = GetComponent<Text>();

	}

    void Update()
    {
		timeCounter += Time.unscaledDeltaTime;
		frameCounter++;

		if (timeCounter >= UpdateTime)
		{
			float fps = UpdateTime == 0 ? 1 / Time.unscaledDeltaTime : frameCounter / UpdateTime;
			text.text = Mathf.RoundToInt(fps).ToString() + " FPS";

			timeCounter -= UpdateTime;
			frameCounter = 0;
		}
	}
}
