using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideUI : MonoBehaviour
{
	public GameObject UI;

	bool on;

    void Update()
    {
		if(Input.GetKeyDown(KeyCode.H))
		{
			on = !on;
			UI.SetActive(on);
		}
    }
}
