using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;
using Valve.VR;
using Valve.VR.InteractionSystem.Sample;
using Valve.VR.Extras;

public enum TutorialStates
{
	nothing = -1, assemblyPicking, modelAttaching, modelRotating, modeSwitching, partAttaching, partUnfolding, Finished
}

public class ButtonHintsController : MonoBehaviour
{
	Hand hand;
	public bool MainHand
	{
		get { return hand.isMainHand; }
	}

	ControllerButtonHints controllerButtonHints;
	SteamVR_LaserPointer steamVR_LaserPointer;
	bool _mainHand;
	TutorialStates currentTutorialState;
	int trigger = 2;
	int teleport = 1;
	int menu = 9;
	Coroutine coroutine;

	void Start()
    {
		hand = transform.parent.parent.gameObject.GetComponent<Hand>();
		steamVR_LaserPointer = hand.gameObject.GetComponent<SteamVR_LaserPointer>();
		controllerButtonHints = GetComponent<ControllerButtonHints>();

		_mainHand = MainHand;
		if (_mainHand)
		{
			coroutine = StartCoroutine(Tutorial());
		}
	}

	private void Update()
	{
		if (_mainHand != MainHand)
		{
			_mainHand = MainHand;

			if (_mainHand)
			{
				coroutine = StartCoroutine(Tutorial());
			}
			else
			{
				if (coroutine != null)
				{
					StopCoroutine(coroutine);
					coroutine = null;
				}
				
				ControllerButtonHints.HideAllTextHints(hand);
			}
		}
		else if (MainHand && TutorialState.restartTheTutorial)
		{
			if (coroutine != null)
			{
				StopCoroutine(coroutine);
				coroutine = null;
			}

			TutorialState.currentTutorialState = TutorialStates.assemblyPicking;
			TutorialState.wantedTutorialState = TutorialStates.assemblyPicking;
			TutorialState.restartTheTutorial = false;

			coroutine = StartCoroutine(Tutorial());
		}
	}

	private IEnumerator Tutorial()
	{
		currentTutorialState = TutorialState.currentTutorialState;
		TutorialStates _currentTutorialState = TutorialStates.nothing;

		yield return new WaitUntil(() => controllerButtonHints.initialized);

		while (true)
		{
			yield return new WaitForEndOfFrame();

			if ((int)TutorialState.wantedTutorialState > (int)currentTutorialState)
			{
				currentTutorialState = TutorialState.wantedTutorialState;
			}

			if (currentTutorialState != _currentTutorialState)
			{
				_currentTutorialState = currentTutorialState;
				TutorialState.currentTutorialState = currentTutorialState;

				if (ChangeState(currentTutorialState))	yield break;
			}
		}
	}

	private bool ChangeState(TutorialStates state)
	{
		

		//assemblyPicking, modelAttaching, modelRotating, modeSwitching, partAttaching, partUnfolding, Finisher, Finished

		switch (state)
		{
			case TutorialStates.assemblyPicking:
				ShowHint(trigger, "Use trigger - to pick the assembly");
				break;
			case TutorialStates.modelAttaching:
				ShowHint(trigger, "Pick up the model, using your controller");
				break;
			case TutorialStates.modelRotating:
				ShowHint(teleport, "Move your hand, to rotate the model", false);
				break;
			case TutorialStates.modeSwitching:
				ShowHint(menu, "Press this button, to switch into inspection mode");
				break;
			case TutorialStates.partAttaching:
				ShowHint(trigger, "Use your controller, to pick up a blue part");
				break;
			case TutorialStates.partUnfolding:
				ShowHint(teleport, "You can hold this button, to unfold the blue part");
				break;
			case TutorialStates.Finished:
				ControllerButtonHints.HideAllTextHints(hand);
				return true;
		}

		return false;
	}

	private void ShowHint(int actionIndex, string text, bool highlightButton = true)
	{
		ISteamVR_Action_In action = SteamVR_Input.actionsIn[actionIndex];

		ControllerButtonHints.HideAllTextHints(hand);
		ControllerButtonHints.ShowTextHint(hand, action, text, highlightButton);
	}
}
