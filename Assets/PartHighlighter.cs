using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;
using WiCAM.Pn4000.Geometry3D.Model3D.Assembly;

[System.Serializable]
public enum ColorType { RetainColor, Default, ByType, ByID }

public class PartHighlighter : MonoBehaviour
{
	public class VisibilityCategories
	{
		public bool unknown;
		public bool unfoldableSheetMetal;
		public bool flatSheetMetal;
		public bool smallPart;

		private PartHighlighter partHighlighter;

		public VisibilityCategories(PartHighlighter partHighlighter)
		{
			this.partHighlighter = partHighlighter;

			unknown = true;
			unfoldableSheetMetal = true;
			flatSheetMetal = true;
			smallPart = true;
		}

		public void EnableCategory(int num)
		{
			switch (num)
			{
				case 0:
					unknown = true;
					break;
				case 1:
					unfoldableSheetMetal = true;
					break;
				case 2:
					flatSheetMetal = true;
					break;
				case 3:
					smallPart = true;
					break;
			}

			partHighlighter.FilterParts();
		}

		public void DisableCategory(int num)
		{
			switch (num)
			{
				case 0:
					unknown = false;
					break;
				case 1:
					unfoldableSheetMetal = false;
					break;
				case 2:
					flatSheetMetal = false;
					break;
				case 3:
					smallPart = false;
					break;
			}

			partHighlighter.FilterParts();
		}
	}

	public enum InspectionType { ModelInspection, PartInspection }
	public enum MaterialType { Solid, Cholo }
	

	public Material highlight;
	public Material notHighlight;
	[HideInInspector]
	public GameObject pivotHolder;
	public InspectionType startInspectionType;
	[HideInInspector]
	public InspectionType inspectionType;
	public Color defaultColor;
	[HideInInspector]
	public DisassemblyModelLoader disassemblyModelLoader;
	public VisibilityCategories visibilityCategories;

	private Material currentDefaultMaterial;
	private List<PickupInspection> leftHandHighlight;
	private List<PickupInspection> rightHandHighlight;
	private PartInfo currentLeftHandHeld, currentRightHandHeld;
	private List<GameObject> childGameObjects;
	private int leftHandID;
	private int rightHandID;
	

	public void StartUp()
	{
		childGameObjects = new List<GameObject>();
		visibilityCategories = new VisibilityCategories(this);

		foreach (Transform child in transform)
		{
			childGameObjects.Add(child.gameObject);
		}
	}

	public void ChangeInspectionMode(InspectionType type)
	{
		inspectionType = type;

		if (type == InspectionType.ModelInspection)
		{
			pivotHolder.GetComponent<Interactable>().enabled = true;
			pivotHolder.GetComponent<MeshRenderer>().enabled = false;
			foreach (Collider collider in pivotHolder.GetComponents<Collider>())
			{
				collider.enabled = true;
			}

			foreach (GameObject child in childGameObjects)
			{
				child.GetComponent<Interactable>().enabled = false;
				child.GetComponent<Collider>().enabled = false;
			}

			MaterialParts(MaterialType.Solid);
		}
		else if (type == InspectionType.PartInspection)
		{
			pivotHolder.GetComponent<Interactable>().enabled = false;
			pivotHolder.GetComponent<MeshRenderer>().enabled = false;
			foreach (Collider collider in pivotHolder.GetComponents<Collider>())
			{
				collider.enabled = false;
			}

			foreach (GameObject child in childGameObjects)
			{
				child.GetComponent<Interactable>().enabled = true;
				child.GetComponent<Collider>().enabled = true;
			}

			MaterialParts(MaterialType.Cholo);
		}
	}

	public void FilterParts()
	{
		foreach (GameObject child in childGameObjects)
		{
			DisassemblyPart partInfo = child.GetComponent<PartInfo>().disassemblyPart;

			bool enabled = false;

			if ((visibilityCategories.unknown && partInfo.PartType == DisassemblyPartType.Unknown) ||
				(visibilityCategories.unfoldableSheetMetal && partInfo.PartType == DisassemblyPartType.UnfoldableSheetMetal) ||
				(visibilityCategories.flatSheetMetal && partInfo.PartType == DisassemblyPartType.FlatSheetMetal) ||
				(visibilityCategories.smallPart && partInfo.PartType == DisassemblyPartType.SmallPart))
			{
				enabled = true;
			}

			if (!enabled)
				child.GetComponent<PickupInspection>().PrepareForDisable();
			child.SetActive(enabled);
		}
	}

	public void ColorParts(ColorType colorType, Material material = null)
	{
		disassemblyModelLoader.currentColorType = colorType;

		foreach (GameObject child in childGameObjects)
		{
			PickupInspection pickupInspection = child.GetComponent<PickupInspection>();
			PartInfo partInfo = child.GetComponent<PartInfo>();
			Color color = new Color(0, 0, 1, 1);

			switch (colorType)
			{
				case ColorType.RetainColor:
					break;

				case ColorType.Default:
					color = defaultColor;
					break;

				case ColorType.ByType:
					DisassemblyPartType type = partInfo.disassemblyPart.PartType;
					
					switch (type)
					{
						case DisassemblyPartType.Unknown:
							color = Color.red;
							break;
						case DisassemblyPartType.UnfoldableSheetMetal:
							color = Color.cyan;
							break;
						case DisassemblyPartType.SmallPart:
							color = Color.green;
							break;
						case DisassemblyPartType.FlatSheetMetal:
							color = Color.magenta;
							break;
					}
					break;

				case ColorType.ByID:
					float ID = partInfo.disassemblyPart.ID;

					float r = ((Mathf.Pow(ID, 3) * 3));
					r = r / Mathf.Pow(10, IntLength((int)r));

					float g = ((Mathf.Pow(ID, 1) * 2));
					g = g / Mathf.Pow(10, IntLength((int)g));

					float b = ((Mathf.Pow(ID, 2) * 1));
					b = b / Mathf.Pow(10, IntLength((int)b));

					color = new Color(r, g, b);
					break;

				
			}

			pickupInspection.ChangeMaterial(color, material);
			
		}
		
	}

	private int IntLength(int i)
	{
		if (i == 0)
			return 1;
		return (int)Mathf.Floor(Mathf.Log10(i)) + 1;
	}

	private void MaterialParts(MaterialType materialType)
	{
		if (materialType == MaterialType.Solid)
		{
			ColorParts(disassemblyModelLoader.currentColorType, highlight);
			currentDefaultMaterial = highlight;
		}
		else if (materialType == MaterialType.Cholo)
		{
			ColorParts(disassemblyModelLoader.currentColorType, notHighlight);
			currentDefaultMaterial = notHighlight;
		}
	}

	public void SwapInspectionType()
	{
		if (inspectionType == InspectionType.ModelInspection)
		{
			ChangeInspectionMode(InspectionType.PartInspection);
		}
		else if (inspectionType == InspectionType.PartInspection)
		{
			ChangeInspectionMode(InspectionType.ModelInspection);
		}
	}

	public void HighlightParts(int id, Hand hand, PartInfo currentPart)
	{
		bool leftHand = hand.handType == Valve.VR.SteamVR_Input_Sources.LeftHand;
		List<PickupInspection> highlighted = new List<PickupInspection>();

		if (leftHand && rightHandHighlight != null && rightHandID == id)
		{
			highlighted = rightHandHighlight;
		}
		else if (!leftHand && leftHandHighlight != null && leftHandID == id)
		{
			highlighted = leftHandHighlight;
		}
		else
		{
			currentPart.GetComponent<PickupInspection>().ChangeMaterial(currentPart.GetComponent<PickupInspection>().currentColor, highlight);

			foreach (GameObject child in childGameObjects)
			{
				PartInfo partInfo = child.GetComponent<PartInfo>();

				if (partInfo.CompareID(id))
				{
					PickupInspection pickupInspection = partInfo.gameObject.GetComponent<PickupInspection>();
					highlighted.Add(pickupInspection);
				}
			}

			HighlightSpecificParts(highlighted);
		}
		
		if (leftHand)
		{
			leftHandHighlight = highlighted;
			currentLeftHandHeld = currentPart;
			leftHandID = id;
		}
		else
		{
			rightHandHighlight = highlighted;
			currentRightHandHeld = currentPart;
			rightHandID = id;
		}
	}

	private void HighlightSpecificParts(List<PickupInspection> parts)
	{
		if (parts != null)
		{
			foreach (PickupInspection part in parts)
			{
				//part.ChangeMaterial(highlight);
			}
		}
	}

	private void DeHighlightSpecificParts(List<PickupInspection> parts)
	{
		if (parts != null)
		{
			foreach (PickupInspection part in parts)
			{
				//part.ChangeMaterial(notHighlight);
			}
		}
	}

	private void OnDestroy()
	{
		foreach (GameObject child in childGameObjects)
		{
			Destroy(child);
		}
	}

	public void DeHighlightParts(Hand hand)
	{
		if (hand.handType == Valve.VR.SteamVR_Input_Sources.LeftHand)
		{
			if (rightHandHighlight == null || leftHandID != rightHandID)
				DeHighlightSpecificParts(leftHandHighlight);
			if (inspectionType == InspectionType.PartInspection)
				currentLeftHandHeld.GetComponent<PickupInspection>().ChangeMaterial(currentLeftHandHeld.GetComponent<PickupInspection>().currentColor, notHighlight);
			leftHandHighlight = null;
		}
		else if (hand.handType == Valve.VR.SteamVR_Input_Sources.RightHand)
		{
			if (leftHandHighlight == null || rightHandID != leftHandID)
				DeHighlightSpecificParts(rightHandHighlight);
			if (inspectionType == InspectionType.PartInspection)
				currentRightHandHeld.GetComponent<PickupInspection>().ChangeMaterial(currentRightHandHeld.GetComponent<PickupInspection>().currentColor, notHighlight);
			rightHandHighlight  = null;
		}
	}
}
