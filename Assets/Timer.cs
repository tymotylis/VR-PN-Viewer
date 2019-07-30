using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Timer : MonoBehaviour
{
	public UnityEvent events;
	public float minIntermission, maxIntermission;

	private float previousTick;
	private float intermission;

	private void Start()
	{
		RandomizeIntermission();
	}

	void Update()
    {
		if (minIntermission > maxIntermission)
		{
			Debug.Log("Incorrect Input!");
			return;
		}

		if (previousTick + intermission <= Time.time)
		{
			events.Invoke();

			RandomizeIntermission();
			previousTick = Time.time;
		}
	}

	private void RandomizeIntermission()
	{
		intermission = Random.Range(minIntermission, maxIntermission);
	}
}
