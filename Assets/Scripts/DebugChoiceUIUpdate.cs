using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class DebugChoiceUIUpdate : MonoBehaviour
{
	public ChoiceController choiceController;

	private Button button;

	private void Start()
	{
		button = GetComponent<Button>();
	}

	public void Change(string change)
	{
		bool success = int.TryParse(change, out int number);

		button.onClick.RemoveAllListeners();
		if (success)
		{
			button.onClick.AddListener(() => choiceController.ChooseChoice(number));
		}
	}
}
