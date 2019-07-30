using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Highlighter : MonoBehaviour
{
	public Material Highlight;
	public Material Normal;
	public float updateTime;

	float timeCounter;
	int childCount;
	int childNumber;
	MeshRenderer[] children;

    void Start()
    {
		childCount = transform.childCount;
		children = new MeshRenderer[childCount];

		for (int i = 0; i < childCount; i++)
		{
			children[i] = transform.GetChild(i).GetChild(0).GetChild(0).GetComponent<MeshRenderer>();
		}
	}

    void Update()
    {
		timeCounter += Time.deltaTime;

		if (timeCounter >= updateTime)
		{
			timeCounter -= updateTime;

			children[childNumber].material = Highlight;
			int previous = childNumber > 0 ? childNumber - 1 : childCount - 1;
			children[previous].material = Normal;

			childNumber++;
			if (childNumber == childCount) childNumber = 0;
		}
    }
}
