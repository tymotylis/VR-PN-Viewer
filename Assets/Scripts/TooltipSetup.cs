using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WiCAM.Pn4000.Geometry3D.Model3D.Assembly;

namespace Valve.VR.InteractionSystem
{
	public class TooltipSetup : MonoBehaviour
	{
		public Text title;
		public Text dimensions;
		public Text numOfBends;
		public Text partType;
		public Text thickness;
		public GameObject holderPanel;


		private void Awake()
		{
			Hide();
		}

		public void Show(DisassemblyPart disassemblyPart) //Distributes DisassemblyPart Data, and shows the tooltip
		{
			//if (disassemblyPart.InstanceNumber > 1)
			//	title.text = string.Format("{0}(x{1})", disassemblyPart.Name, disassemblyPart.InstanceNumber);
			//else
				title.text = string.Format("{0}", disassemblyPart.Name);

			dimensions.text = string.Format("{0}x{1}x{2}mm", 
				Mathf.RoundToInt((float)disassemblyPart.LenX),
				Mathf.RoundToInt((float)disassemblyPart.LenY),
				Mathf.RoundToInt((float)disassemblyPart.LenZ));

			if (disassemblyPart.BendsCount > 0)
				numOfBends.text = string.Format("{0} Bends", disassemblyPart.BendsCount);
			else
				numOfBends.text = "";

			partType.text = string.Format("{0}", disassemblyPart.PartType);

			if (disassemblyPart.Thickness > 0)
				thickness.text = string.Format("{0}mm thickness", disassemblyPart.Thickness);
			else
				thickness.text = "";

			holderPanel.SetActive(true);
		}

		public void AvoidCollider() //Moves out of the way of the held model
		{
			holderPanel.transform.localPosition = new Vector3(0, 0, 0);
		}

		public void Hide() //Hides the tooltip
		{
			holderPanel.SetActive(false);
		}
	}
}