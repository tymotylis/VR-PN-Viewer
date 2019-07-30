using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
	public GameObject[] prefabs;

	public void SpawnBox(float delay = 0)
	{
		if (delay > 0)
		{
			StartCoroutine(DelayBoxSpawn(delay));
			return;
		}

		if (prefabs == null)
		{
			Debug.LogError("Prefabs is empty!");
			return;
		}

		GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];

		Instantiate(prefab, transform.position, Quaternion.identity, transform);
	}

	private IEnumerator DelayBoxSpawn(float delay)
	{
		yield return new WaitForSeconds(delay);

		SpawnBox();
	}
}
