using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartColoring : MonoBehaviour
{
	public DisassemblyModelLoader disassemblyModelLoader;
	public GlobalHaptics globalHaptics;

	public void ColorParts(int colorType)
	{
		if (colorType != (int)disassemblyModelLoader.currentColorType)
		{
			globalHaptics.Trigger(0);
			disassemblyModelLoader.ColorParts(colorType);
		}
	}
}
