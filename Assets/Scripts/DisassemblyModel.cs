using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DisassemblyModel
{
	public bool enabled = true;
	public string path;
	public Vector3 position;
	public Vector3 rotation;
	public Mesh previewMesh;

	public DisassemblyModel(string path, Vector3 position, Vector3 rotation, Mesh previewMesh = null, bool enabled = true)
	{
		this.path = path;
		this.position = position;
		this.rotation = rotation;
		this.previewMesh = previewMesh;
		this.enabled = enabled;
	}
}
