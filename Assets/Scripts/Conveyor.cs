using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Conveyor : MonoBehaviour
{
	public Vector2 direction;
	public float strength;

	private List<Rigidbody> touchingObjects;

	private void Start()
	{
		touchingObjects = new List<Rigidbody>();
	}

	void FixedUpdate()
    {
		Vector3 force = new Vector3(direction.x, 0, direction.y).normalized * strength * Time.fixedDeltaTime;

		List<Rigidbody> toRemove = new List<Rigidbody>();

		foreach (Rigidbody rigidbody in touchingObjects)
		{
			if (rigidbody != null) //Checks if rigidbody wasnt removed
				rigidbody.velocity += force;
			else
				toRemove.Add(rigidbody);
		}

		foreach (Rigidbody remove in toRemove) //Removes marked rigidbodies from the list
		{
			touchingObjects.Remove(remove);
		}
    }

	private void OnTriggerEnter(Collider other)
	{
		Rigidbody rigidbody = other.GetComponent<Rigidbody>();

		if (rigidbody != null)
		{
			touchingObjects.Add(rigidbody);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		Rigidbody rigidbody = other.GetComponent<Rigidbody>();

		if (touchingObjects.Contains(rigidbody))
		{
			touchingObjects.Remove(rigidbody);
		}
	}
}
