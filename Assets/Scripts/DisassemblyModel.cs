using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DisassemblyModel
{
	public bool enabled = true;
	public string path;
	public Mesh previewMesh;

	public DisassemblyModel(string path, Mesh previewMesh = null, bool enabled = true)
	{
		this.path = path;
		this.previewMesh = previewMesh;
		this.enabled = enabled;
	}
}
