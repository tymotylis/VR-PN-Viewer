using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AssemblyFolderUpdater : MonoBehaviour
{
	public AssemblyFolderUpdate assemblyFolderUpdate;
	public InputField inputField;

	public void UpdateUpdater()
	{
		assemblyFolderUpdate.ChangePath(inputField.text);
	}
}
