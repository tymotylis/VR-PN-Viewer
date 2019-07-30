using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WiCAM.Pn4000.Geometry3D.Model3D.Assembly;

public class PartInfo : MonoBehaviour
{
	public DisassemblyPart disassemblyPart;

	public bool CompareID(int id)
	{
		return disassemblyPart.ID == id;
	}
}
