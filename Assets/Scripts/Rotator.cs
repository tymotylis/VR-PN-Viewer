using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotator : MonoBehaviour
{
	public float Speed;

    void Start()
    {
        
    }

    void Update()
    {
		transform.rotation = Quaternion.Euler(transform.rotation.x, transform.rotation.eulerAngles.y + Time.deltaTime * Speed, transform.rotation.z);

	}
}
