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

		if (previousTick + intermission <= Time.time) //When the time is due - triggers events and restarts the timer
		{
			events.Invoke();

			RandomizeIntermission();
			previousTick = Time.time;
		}
	}

	private void RandomizeIntermission() //Change intermission time to between two values
	{
		intermission = Random.Range(minIntermission, maxIntermission);
	}
}
