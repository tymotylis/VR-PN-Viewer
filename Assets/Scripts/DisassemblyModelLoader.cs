using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WiCAM.Pn4000.Geometry3D.Model3D.Assembly;
using System.Windows.Media.Media3D;
using Valve.VR.InteractionSystem;

public class DisassemblyModelLoader : MonoBehaviour
{
	public enum ColliderType { BoxCollider, MeshCollider }

	public Vector3 positionOffset;
	public GameObject unbendablePartPrefab;
	public GameObject bendablePartPrefab;
	public GameObject holderPrefab;
	public GameObject pivotPrefab;
	public ColliderType colliderType;
	[HideInInspector]
	public ColorType currentColorType;
	public GameObject[] enableDuringModelShow;
	public ColorType defaultColorType;

	private PartHighlighter partHighlighter;
	private GameObject currentModel;
	private GameObject holder;

	private void Start()
	{
		currentColorType = defaultColorType;
		SwitchShowGameobjects(false);
	}

	public void LoadModel(DisassemblyModel model)
	{
		ClearModel();

		GameObject holder = GenerateParts(model.path);
		SwitchShowGameobjects(true);

		currentModel = holder;
	}

	private void SwitchShowGameobjects(bool enable)
	{
		foreach (GameObject go in enableDuringModelShow)
		{
			go.SetActive(enable);
		}
	}

	public void EnableCategory(int num)
	{
		if (partHighlighter != null)
			partHighlighter.visibilityCategories.EnableCategory(num);
	}

	public void DisableCategory(int num)
	{
		if (partHighlighter != null)
			partHighlighter.visibilityCategories.DisableCategory(num);
	}

	public void SwapInspectionType()
	{
		partHighlighter.SwapInspectionType();
	}

	public void ColorParts(int colorType)
	{
		ColorParts((ColorType)colorType);
	}

	public void ColorParts(ColorType colorType)
	{
		currentColorType = colorType;

		if (partHighlighter != null)
			partHighlighter.ColorParts(colorType, null);
	}

	public void ClearModel()
	{
		if (currentModel != null)
		{
			Destroy(currentModel);
			currentModel = null;
		}

		SwitchShowGameobjects(false);
	}


	private GameObject GenerateParts(string folderName)
	{

		Transform pivotHolder = Instantiate(pivotPrefab).transform;

		
		pivotHolder.gameObject.name = folderName;

		string fullPath = "Assets/Resources/" + folderName + "/Parts.xml";
		List<DisassemblyPart> parts = PartsReaderWriter.LoadDisassemblyParts(fullPath);

		Vector3 vectorSum = Vector3.zero;
		int numOfEntries = 0;

		holder = Instantiate(holderPrefab);
		partHighlighter = holder.GetComponent<PartHighlighter>();
		holder.gameObject.name = "object";

		foreach (DisassemblyPart part in parts)
		{
			//if (part.InstanceNumber == 1)
				//continue;

			for (int i = 0; i < part.InstanceNumber; i++)
			{
				/*Matrix3D matrix3D = part.Matrixes[i];
				Vector3 position = matrix3D.ExtractPosition();
				Quaternion rotation = matrix3D.ExtractRotation();*/

				GameObject model = Resources.Load<GameObject>(folderName + "/" + part.ID.ToString() + "_" + i);
				Mesh mesh = model.GetComponentInChildren<MeshFilter>(true).sharedMesh;

				GameObject partObject = Instantiate(unbendablePartPrefab, Vector3.zero, Quaternion.identity, holder.transform);
				partObject.name = string.Format("Part ID:{0}, num:{1}", part.ID, i);
				PickupInspection pickupInspection = partObject.GetComponent<PickupInspection>();
				partObject.GetComponent<PickupInspection>().baseMesh = mesh;
				if (part.PartType == DisassemblyPartType.UnfoldableSheetMetal)
				{
					Mesh changeMesh = Resources.Load<GameObject>(folderName + "/" + part.ID.ToString() + "_" + i + "_unfold").GetComponentInChildren<MeshFilter>(true).sharedMesh;
					pickupInspection.changeMesh = changeMesh;

					//partObject.GetComponent<CombineToBlendShapes>().Execute();
				}

				

				partObject.GetComponent<PartInfo>().disassemblyPart = part;
				pickupInspection.partHighlighter = partHighlighter;
				pickupInspection.LoadRenderer(false);
				if (colliderType == ColliderType.BoxCollider)
				{
					partObject.AddComponent<BoxCollider>();
				}
				else if (colliderType == ColliderType.MeshCollider)
				{
					MeshCollider meshCollider = partObject.AddComponent<MeshCollider>();
					meshCollider.sharedMesh = mesh;
					meshCollider.convex = true;
				}


				
				Vector3 center = mesh.bounds.center / 1000;
				vectorSum += center;
				numOfEntries++;
			}
		}

		partHighlighter.StartUp();

		partHighlighter.pivotHolder = pivotHolder.gameObject;
		partHighlighter.disassemblyModelLoader = this;
		partHighlighter.ChangeInspectionMode(PartHighlighter.InspectionType.ModelInspection);
		partHighlighter.ColorParts(currentColorType);
		

		Vector3 midPointHeightOffset = new Vector3(0, 1, 0);
		Quaternion rotation = Quaternion.Euler(new Vector3(-90, 90, 0)); ;

		holder.transform.position = -(vectorSum / numOfEntries);
		
		holder.transform.localScale = new Vector3(0.001f, 0.001f, 0.001f);

		pivotHolder.position = midPointHeightOffset;
		pivotHolder.transform.position += positionOffset;

		holder.transform.SetParent(pivotHolder, false);
		pivotHolder.rotation = rotation;


		return pivotHolder.gameObject;
	}

	public static Matrix4x4 ConvertMatrix(Matrix3D matrix3D)
	{
		Matrix4x4 matrix4X4 = new Matrix4x4(
					new Vector4((float)matrix3D.M11, (float)matrix3D.M12, (float)matrix3D.M13, 0),
					new Vector4((float)matrix3D.M21, (float)matrix3D.M22, (float)matrix3D.M23, 0),
					new Vector4((float)matrix3D.M31, (float)matrix3D.M32, (float)matrix3D.M33, 0),
					new Vector4(0, 0, 0, 1));

		return matrix4X4;
	}
}