using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace Valve.VR.Extras
{
	[RequireComponent(typeof(SteamVR_LaserPointer))]
	public class VRUIInput : MonoBehaviour
	{
		private SteamVR_LaserPointer laserPointer;
		private Button button;

		private void OnEnable()
		{
			laserPointer = GetComponent<SteamVR_LaserPointer>();
			laserPointer.PointerIn -= HandlePointerIn;
			laserPointer.PointerIn += HandlePointerIn;
			laserPointer.PointerOut -= HandlePointerOut;
			laserPointer.PointerOut += HandlePointerOut;
			laserPointer.PointerClick -= HandlePointerClick;
			laserPointer.PointerClick += HandlePointerClick;

			//trackedController.TriggerClicked -= HandleTriggerClicked;
			//trackedController.TriggerClicked += HandleTriggerClicked;
		}

		private void HandleTriggerClicked(object sender)
		{
			if (EventSystem.current.currentSelectedGameObject != null)
			{
				ExecuteEvents.Execute(EventSystem.current.currentSelectedGameObject, new PointerEventData(EventSystem.current), ExecuteEvents.submitHandler);
			}
		}

		private void HandlePointerIn(object sender, PointerEventArgs e)
		{
			button = e.target.GetComponent<Button>();
			if (button != null)
			{
				button.Select();
				//Debug.Log("HandlePointerIn", e.target.gameObject);
			}
		}

		private void HandlePointerClick(object sender, PointerEventArgs e)
		{
			if (button != null)
			{
				button.onClick.Invoke();
			}
		}

		private void HandlePointerOut(object sender, PointerEventArgs e)
		{

			button = e.target.GetComponent<Button>();
			if (button != null)
			{
				EventSystem.current.SetSelectedGameObject(null);
				//Debug.Log("HandlePointerOut", e.target.gameObject);
				button = null;
			}
		}
	}
}