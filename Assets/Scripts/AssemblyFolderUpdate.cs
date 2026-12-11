using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[ExecuteInEditMode]
public class AssemblyFolderUpdate : MonoBehaviour
{
	public string assemblyFolderPath;
	public InputField inputField;
	public TextFadeOut textFadeOut;
	public ChoiceController choiceController;

	private void Start()
	{
		string currentAssemblyPath = PlayerPrefs.GetString("assemblyFolder");

		assemblyFolderPath = currentAssemblyPath;
		inputField.text = currentAssemblyPath;
	}

	public void ChangePath(string text)
	{
		if (assemblyFolderPath != text)
		{
			assemblyFolderPath = text;

			PlayerPrefs.SetString("assemblyFolder", assemblyFolderPath);
			PlayerPrefs.Save();

			textFadeOut.Blink();
			if (choiceController.active) choiceController.Refresh();
		}
	}

	private void Update()
	{
		string currentAssemblyPath = PlayerPrefs.GetString("assemblyFolder");

		ChangePath(currentAssemblyPath);
	}
}
