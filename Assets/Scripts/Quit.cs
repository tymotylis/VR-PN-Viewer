using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Quit : MonoBehaviour
{
    void Update()
    {
		if (Input.GetKey("escape"))
		{
			QuitApp();
		}
	}

	public void QuitApp()
	{
		Application.Quit();
	}
}
