using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BendingController : MonoBehaviour
{
	public float bendDuration;
	public bool isBent, finishedAction;

	private SkinnedMeshRenderer skinnedMeshRenderer;
	private Mesh mesh;
	private bool hasBlendShapes;

	public void ChangeBendState(bool bent)
	{
		isBent = bent;
	}

	void Start()
    {
		
	}

    void Update()
    {
		GameObject child = transform.GetChild(0).gameObject;

		skinnedMeshRenderer = child.GetComponent<SkinnedMeshRenderer>();

		if (skinnedMeshRenderer == null)
		{
			hasBlendShapes = false;
			return;
		}

		mesh = skinnedMeshRenderer.sharedMesh;


		if (!hasBlendShapes)
		{
			finishedAction = true;
			hasBlendShapes = mesh.blendShapeCount >= 1;

			if (hasBlendShapes)
			{
				skinnedMeshRenderer.SetBlendShapeWeight(0, 0);
				isBent = true;
				finishedAction = true;
			}
		}
		else
		{
			float maxBend = mesh.GetBlendShapeFrameWeight(0, 0);
			float currentbend = skinnedMeshRenderer.GetBlendShapeWeight(0);

			if ((!isBent && currentbend == maxBend) | (isBent && currentbend == 0))
			{
				finishedAction = true;
			}
			else
			{
				float bentAmount = (isBent ? -1 : 1) * Time.deltaTime * (maxBend / bendDuration);

				if (!isBent && currentbend + bentAmount >= maxBend)
				{
					finishedAction = true;
					skinnedMeshRenderer.SetBlendShapeWeight(0, maxBend);
				}
				else if (isBent && currentbend + bentAmount <= 0)
				{
					finishedAction = true;
					skinnedMeshRenderer.SetBlendShapeWeight(0, 0);
				}
				else
				{
					finishedAction = false;
					skinnedMeshRenderer.SetBlendShapeWeight(0, currentbend + bentAmount);
				}
			}
		}
    }
}
