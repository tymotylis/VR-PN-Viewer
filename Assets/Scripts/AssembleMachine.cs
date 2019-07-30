using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class AssembleMachine : MonoBehaviour
{
	private List<FillablePart> parts;

	bool fullyFilled = false;

	private void Start()
	{
		parts = new List<FillablePart>();

		foreach(Transform t in transform)
		{
			FillablePart part = t.GetComponent<FillablePart>();

			if (part != null)
			{
				parts.Add(part);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!FullyFilled() && other.CompareTag("FillPart"))
		{
			bool found = false;

			foreach (FillablePart part in parts)
			{
				if (part.IsMatching(other.gameObject))
				{
					part.Fill();
					Destroy(other.gameObject);

					found = true;
					FullyFilled();
					break;
				}
				
			}

			if (!found)
			{
				Debug.LogWarning("Matching fill not found!");
			}

		}
	}

	private bool FullyFilled()
	{
		if (fullyFilled) return true;

		bool filled = true;
		foreach(FillablePart part in parts)
		{
			if (!part.isFilled)
			{
				filled = false;
				break;
			}
		}

		fullyFilled = filled;
		return filled;
	}
}
