using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BoxDespawner : MonoBehaviour
{
	public UnityEvent onDespawn;
	public string gameTag;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag(gameTag))
		{
			onDespawn.Invoke();
			Destroy(other.gameObject.transform.parent.gameObject);
		}
	}
}
