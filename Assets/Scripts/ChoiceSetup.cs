using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class ChoiceSetup : MonoBehaviour
{
	public Text text;
	public MeshFilter preview;
	public float meshMultiplier;

    public void Setup(DisassemblyModel setup, int number = -1)
	{
		string name = Path.GetFileName(setup.path);

		if (number == -1)
			text.text = name;
		else
			text.text = string.Format("{0} ({1})", name, number);
		Mesh mesh = setup.previewMesh;

		if (mesh == null) return;
		float size = Mathf.Max(mesh.bounds.size.x, mesh.bounds.size.y, mesh.bounds.size.z);
		size = meshMultiplier / size;

		preview.mesh = setup.previewMesh;
		preview.gameObject.transform.localScale = new Vector3(size, size, size);
	}
}
