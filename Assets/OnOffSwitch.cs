using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class OnOffSwitch : MonoBehaviour
{
	public bool callOnEnable;
	public bool startOn;
	public UnityEvent On;
	public UnityEvent Off;
	public bool OnBool
	{
		get { return onBool; }
		set
		{
			onBool = value;
			if (onBool) On.Invoke();
			else Off.Invoke();
		}
	}

	bool onBool;

	private void Awake()
	{
		OnBool = startOn;
	}

	public void Switch()
	{
		OnBool = !OnBool;
	}

	private void OnEnable()
	{
		OnBool = OnBool;
	}
}
