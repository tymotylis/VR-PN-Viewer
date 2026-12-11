using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class GlobalHaptics : MonoBehaviour
{
	public float duration;

	[Range(0, 200)]
	[Tooltip("5 - Unstable and weird, 50 - pretty strong, 100 - very strong, 200 - crazy")]
	public float frequency;
	
	[Range(0, 1)]
	[Tooltip("0.001 - barely felt, 0.1 - medicore, 1 - regular")]
	public float strength;

	[Space(20)]
	public Hand hand1;
	public Hand hand2;

	public void Trigger(float duration = -1, float frequency = -1, float strength = -1) 
    {
		if (duration == -1) duration = this.duration;
		if (frequency == -1) frequency = this.frequency;
		if (strength == -1) strength = this.strength;

		StartCoroutine(TriggerHapticsWithDelay(duration, frequency, strength));
	}

	public void Trigger(int specialHaptics)
	{

		switch(specialHaptics)
		{
			case (0):
				Trigger(0.2f, 100, 0.1f);
				break;
			default:
				Trigger();
				break;
		}
	}

	private IEnumerator TriggerHapticsWithDelay(float duration, float frequency, float strength)
	{
		yield return null;
		
		hand1.TriggerHapticPulse(duration, frequency, strength);
		hand2.TriggerHapticPulse(duration, frequency, strength);
	}
}
