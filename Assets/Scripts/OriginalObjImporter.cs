using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Globalization;
using System;

public static class OriginalObjImporter
{
    public static Mesh LoadMesh(string path)
	{
		//reading and splitting .obj data to vertices and triangles
		string objFile = File.ReadAllText(path);
		SplitGeometryData(objFile, out List<Vector3> vertices, out List<Vector3Int> triangles);

		//assigning geometry to the final mesh
		Mesh mesh = AssignGeometry(vertices, triangles);

		return mesh;
	}

	public static void SplitGeometryData(string data, out List<Vector3> vertices, out List<Vector3Int> triangles)
	{
		vertices = new List<Vector3>();
		triangles = new List<Vector3Int>();

		string[] lines = data.Split('\n');

		for (int i = 0; i < lines.Length; i++)
		{
			string l = lines[i];

			if (l == null || l == "" || l.Length <= 1) 
				continue;

			string[] p = l.Split(' ');

			switch (p[0])
			{
				case ("o"):
					break;
				case ("v"):
					vertices.Add(new Vector3(Txt2Flt(p[1]), -Txt2Flt(p[2]), Txt2Flt(p[3])) / 1000);
					break;
				case ("f"):
					triangles.Add(new Vector3Int(Txt2Int(p[1]) - 1, Txt2Int(p[2]) - 1, Txt2Int(p[3]) - 1));
					break;
				default:
					Debug.Log("Fuck You! I" + l + "I");
					break;
			}
		}
	}

	public static Mesh AssignGeometry(List<Vector3> vertices, List<Vector3Int> triangles)
	{
		Mesh mesh = new Mesh();

		Vector3[] newVertices = new Vector3[triangles.Count * 3];
		int[] newTriangles = new int[triangles.Count * 3];
		int n = 0;

		foreach (Vector3Int triangle in triangles)
		{
			newVertices[n] = (vertices[triangle.x]);
			newVertices[n + 1] = (vertices[triangle.y]);
			newVertices[n + 2] = (vertices[triangle.z]);

			newTriangles[n] = (n);
			newTriangles[n + 2] = (n + 1);
			newTriangles[n + 1] = (n + 2);

			n += 3;
		}

		if (newVertices.Length >= 65535)
			mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

		mesh.vertices = newVertices;
		mesh.triangles = newTriangles;

		mesh.RecalculateBounds();
		mesh.Optimize();
		mesh.RecalculateNormals();

		return mesh;
	}

	
	public static int Txt2Int(string text)
	{
		return int.Parse(text);
	}

	public static float Txt2Flt(string text)
	{
		return float.Parse(text, CultureInfo.InvariantCulture);
	}
}


