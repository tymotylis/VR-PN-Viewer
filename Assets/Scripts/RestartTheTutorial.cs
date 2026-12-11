using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class RestartTheTutorial : MonoBehaviour
{
	public DisassemblyModelLoader disassemblyModelLoader;
	public ChoiceController choiceController;

    public void Restart()
	{
		TutorialState.restartTheTutorial = true;
		choiceController.Restart(true);
		disassemblyModelLoader.ClearModel();
	}
}
