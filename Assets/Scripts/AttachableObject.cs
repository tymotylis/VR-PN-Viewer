using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody), typeof(Valve.VR.InteractionSystem.Throwable))]
public class AttachableObject : MonoBehaviour
{
    void Start()
    {
        if (!gameObject.CompareTag("Object"))
		{
			Debug.LogWarning("wrong tag");
			gameObject.tag = "Object";
		}
    }

}
