using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectReturn : MonoBehaviour
{
	public ObjectSpawner spawner;
	public string[] GameTags;

	private void OnTriggerEnter(Collider other)
	{
		if (CheckTag(other.tag))
		{
			spawner.TeleportObject(other.gameObject);
		}
	}

	private bool CheckTag(string tag)
	{
		bool matching = false;

		foreach (string gameTag in GameTags)
		{
			if (tag == gameTag)
			{
				matching = true;
				break;
			}
		}

		return matching;
	}
}
