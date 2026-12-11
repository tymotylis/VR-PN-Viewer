using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WiCAM.Pn4000.Geometry3D.Model3D.Assembly;
using System.Windows.Media.Media3D;
using Valve.VR.InteractionSystem;

public class DisassemblyModelLoader : MonoBehaviour
{
	public Vector3 positionOffset;
	public GameObject unbendablePartPrefab;
	public GameObject bendablePartPrefab;
	public GameObject holderPrefab;
	public GameObject pivotPrefab;
	[HideInInspector]
	public ColorType currentColorType;
	public GameObject[] enableDuringModelShow;
	public ColorType defaultColorType;
	public Vector3 modelBarrierPoint;
	public float minHighestPoint;
	public float rotateSphereMargin;
	public GlobalHaptics globalHaptics;

	private PartHighlighter partHighlighter;
	private GameObject currentModel;
	private GameObject holder;
	private bool isGeneratingParts;

	private void Start()
	{
		currentColorType = defaultColorType;
		SwitchShowGameobjects(false);

	}

	public void LoadModel(DisassemblyModel model)
	{
		ClearModel();

		System.DateTime before = System.DateTime.Now;
		Debug.Log("Model Load Start");

		GenerateParts(model.path);

		System.DateTime after = System.DateTime.Now;
		System.TimeSpan duration = after.Subtract(before);
		Debug.Log("Model Load End, duration: " + duration.Seconds);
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
		if (partHighlighter != null && !isGeneratingParts)
			partHighlighter.visibilityCategories.EnableCategory(num);
	}

	public void DisableCategory(int num)
	{
		if (partHighlighter != null)
			partHighlighter.visibilityCategories.DisableCategory(num);
	}

	public void SwapInspectionType()
	{
		if (TutorialState.currentTutorialState < TutorialStates.modeSwitching) return;

		TutorialState.wantedTutorialState = TutorialStates.partAttaching;
		if (partHighlighter != null)
		{
			partHighlighter.SwapInspectionType();
			globalHaptics.Trigger(0);
		}
			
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


	private void GenerateParts(string folderPath)
	{
		isGeneratingParts = true;

		Transform pivotHolder = Instantiate(pivotPrefab).transform;


		pivotHolder.gameObject.name = folderPath;

		List<DisassemblyPart> parts = PartsReaderWriter.LoadDisassemblyParts(folderPath);

		Bounds sumBounds = new Bounds();

		holder = Instantiate(holderPrefab);
		partHighlighter = holder.GetComponent<PartHighlighter>();
		holder.gameObject.name = "object";

		List<PickupInspection> inspections = new List<PickupInspection>();

		foreach (DisassemblyPart part in parts) //Scrolling through parts
		{
			for (int i = 0; i < part.InstanceNumber; i++) //Scrolling through part (id) instances
			{
				//Regular mesh generation
				string path = folderPath + "/" + part.ID.ToString() + "_" + i + ".obj";


				//yield return new WaitUntil(() => obj.mesh != null);
				//Debug.Log("path end 2" + " " + Time.time);
				Mesh mesh = OriginalObjImporter.LoadMesh(path);

				Mesh changeMesh = null;

				//If Included, change (bend) mesh generation
				if (part.PartType == DisassemblyPartType.UnfoldableSheetMetal)
				{
					path = folderPath + "/" + part.ID.ToString() + "_" + i + "_unfold" + ".obj";
					//yield return new WaitUntil(() => obj.mesh != null);
					changeMesh = OriginalObjImporter.LoadMesh(path);
				}

				//Holder GameObject Instantation, and mesh setup
				GameObject partObject = Instantiate(unbendablePartPrefab, Vector3.zero, Quaternion.identity, holder.transform);
				partObject.name = string.Format("Part ID:{0}, num:{1}", part.ID, i);

				PickupInspection pickupInspection = partObject.GetComponent<PickupInspection>();
				partObject.GetComponent<PickupInspection>().baseMesh = mesh;
				if (part.PartType == DisassemblyPartType.UnfoldableSheetMetal && changeMesh != null)
					pickupInspection.changeMesh = changeMesh;
				partObject.GetComponent<PartInfo>().disassemblyPart = part;
				

				partObject.transform.localPosition = Vector3.zero;
				partObject.transform.localRotation = Quaternion.identity;
				pickupInspection.gameObject.SetActive(true);
				inspections.Add(pickupInspection);
				
			}
		}

		//Renderer and collider setup
		foreach (PickupInspection pickup in inspections)
		{
			GameObject child = new GameObject();
			child.transform.parent = pickup.gameObject.transform;
			child.layer = 13;

			Bounds bounds = pickup.LoadRenderer(false);

			BoxCollider collider = child.AddComponent<BoxCollider>();

			pickup.gameObject.transform.localPosition = bounds.center;
			pickup.origin = bounds.center;
			pickup.volume = bounds.size.x * bounds.size.y * bounds.size.z;
			child.transform.localPosition = -bounds.center;
			

			pickup.partHighlighter = partHighlighter;

			if (sumBounds == new Bounds(Vector3.zero, Vector3.zero))
			{
				sumBounds = bounds;
			}
			else
			{
				sumBounds = CombineBounds(sumBounds, new Bounds(bounds.center, bounds.size));
			}
		}

		partHighlighter.StartUp();
		partHighlighter.pivotHolder = pivotHolder.gameObject;
		partHighlighter.disassemblyModelLoader = this;
		partHighlighter.ChangeInspectionMode(InspectionType.ModelInspection);
		partHighlighter.ColorParts(currentColorType);


		Quaternion rotation = Quaternion.Euler(new Vector3(-90, 90, 0)); ;

		sumBounds.extents = rotation * sumBounds.extents;

		holder.transform.position = -(sumBounds.center);

		//holder.transform.localScale = new Vector3(0.001f, 0.001f, 0.001f);

		float diagonal = Mathf.Sqrt(Mathf.Pow(sumBounds.extents.x, 2) + Mathf.Pow(sumBounds.extents.z, 2));
		pivotHolder.position = modelBarrierPoint + new Vector3(0, sumBounds.extents.y, diagonal);
		

		pivotHolder.GetComponent<SphereCollider>().radius = diagonal + rotateSphereMargin;
		pivotHolder.GetComponent<MachineRotator>().speed = pivotHolder.GetComponent<MachineRotator>().speed * (2 * Mathf.PI * diagonal);
		pivotHolder.GetComponent<MachineRotator>().currentMeshSize = sumBounds.size.x * sumBounds.size.y * sumBounds.size.z;

		float highestPoint = pivotHolder.position.y + sumBounds.extents.y;
		if (highestPoint < minHighestPoint)
		{
			pivotHolder.position += new Vector3(0, minHighestPoint - highestPoint, 0);
		}


		holder.transform.SetParent(pivotHolder, false);
		pivotHolder.rotation = rotation;


		currentModel = pivotHolder.gameObject;
		SwitchShowGameobjects(true);
		isGeneratingParts = false;
	}

	private Bounds CombineBounds(Bounds boundsA, Bounds boundsB)
	{
		float xLow = Mathf.Min(boundsA.min.x, boundsA.max.x, boundsB.min.x, boundsB.max.x);
		float xHigh = Mathf.Max(boundsA.min.x, boundsA.max.x, boundsB.min.x, boundsB.max.x);
		float yLow = Mathf.Min(boundsA.min.y, boundsA.max.y, boundsB.min.y, boundsB.max.y);
		float yHigh = Mathf.Max(boundsA.min.y, boundsA.max.y, boundsB.min.y, boundsB.max.y);
		float zLow = Mathf.Min(boundsA.min.z, boundsA.max.z, boundsB.min.z, boundsB.max.z);
		float zHigh = Mathf.Max(boundsA.min.z, boundsA.max.z, boundsB.min.z, boundsB.max.z);

		Bounds returnBounds = new Bounds();
		returnBounds.SetMinMax(new Vector3(xLow, yLow, zLow), new Vector3(xHigh, yHigh, zHigh));

		return returnBounds;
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