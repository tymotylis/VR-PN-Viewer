using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class CombineToBlendShapes : MonoBehaviour
{
	public Mesh baseMesh;
	public Mesh changeMesh;

	public void Execute()
	{
		SkinnedMeshRenderer skinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();

		skinnedMeshRenderer.localBounds = baseMesh.bounds;

		Vector3[] deltaVertices = new Vector3[baseMesh.vertexCount];
		Vector3[] deltaNormals = new Vector3[baseMesh.vertexCount];

		Vector3[] baseVertices = baseMesh.vertices;
		Vector3[] changeVertices = changeMesh.vertices;

		Vector3[] baseNormals = baseMesh.normals;
		Vector3[] changeNormals = changeMesh.normals;

		if (baseVertices.Length != changeVertices.Length)
		{
			Debug.LogError("Wrong meshes attached! " + baseVertices.Length + "and" + changeVertices.Length + "Vertices in " + gameObject.name);
			return;
		}

		for (int i = 0; i < deltaVertices.Length; i++)
		{
			deltaVertices[i] = changeVertices[i] - baseVertices[i];
			deltaNormals[i] = changeNormals[i] - baseNormals[i];
		}

		baseMesh.ClearBlendShapes();
		baseMesh.AddBlendShapeFrame("Flat Out", 100, deltaVertices, deltaNormals, null);
	}
}
