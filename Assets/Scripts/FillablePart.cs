using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FillablePart : MonoBehaviour
{
	public int matchingPartIndex;
	public Material unfilled, filled;
	[HideInInspector]
	public bool isFilled;

	private MeshRenderer meshRenderer;
	

	private void Start()
	{
		meshRenderer = GetComponent<MeshRenderer>();

		Empty();
	}

	public bool IsMatching(GameObject other)
	{
		return (!isFilled && matchingPartIndex == other.GetComponent<FillPart>().partIndex);
	}

	public void Fill()
	{
		meshRenderer.material = filled;
		isFilled = true;
	}

	public void Empty()
	{
		meshRenderer.material = unfilled;
		isFilled = false;
	}
}
