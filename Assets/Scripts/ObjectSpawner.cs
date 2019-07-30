using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public void TeleportObject(GameObject teleportObject)
	{
		teleportObject.transform.position = transform.position;

		Rigidbody objectRb = teleportObject.GetComponent<Rigidbody>();
		objectRb.velocity = Vector3.zero;
		objectRb.angularVelocity = Vector3.zero;	
	}
}
