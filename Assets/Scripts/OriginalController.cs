using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Valve.VR.InteractionSystem
{
	public class OriginalController : MonoBehaviour
	{
		public Animator smallButtonAnimator;
		public Animator bigButtonAnimator;
		public Animator pointerAnimator;
		public Transform triggerTransform;

		public bool BigButton
		{
			get { return bigButtonAnimator.GetBool("Pressed"); }
			set { bigButtonAnimator.SetBool("Pressed", value); }
		}
		public bool SmallButton
		{
			get { return smallButtonAnimator.GetBool("Pressed"); }
			set { smallButtonAnimator.SetBool("Pressed", value); }
		}
		public bool PointerDown
		{
			get { return pointerAnimator.GetBool("Down"); }
			set { pointerAnimator.SetBool("Down", value); }
		}
		public float Trigger
		{
			get { return Mathf.InverseLerp(-90, -70, triggerTransform.transform.localRotation.eulerAngles.x); }
			set {
				float newValue = Mathf.Clamp(value, 0, 1);
				if (newValue != value) Debug.LogWarning("Tried to set value diffrent than 0f-1f! ");
				triggerTransform.transform.localRotation = Quaternion.Euler(Mathf.Lerp(-90, -70, newValue), 0, 0);
				}
		}

		private void Start()
		{
			SteamVR_Input_Sources handType = transform.parent.parent.gameObject.GetComponent<Hand>().handType;

			foreach (SteamVR_Behaviour_Boolean boolean in GetComponents<SteamVR_Behaviour_Boolean>())
			{
				boolean.ResetHandlers(handType);
			}

			foreach (SteamVR_Behaviour_Single single in GetComponents<SteamVR_Behaviour_Single>())
			{
				single.ResetHandlers(handType);
			}
		}

		public void SetTrigger(SteamVR_Behaviour_Single steamVR_Behaviour_Single, SteamVR_Input_Sources steamVR_Input_Sources, float floatA, float floatB)
		{
			Trigger = floatA;
		}
	}
}