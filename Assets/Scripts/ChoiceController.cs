using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Valve.VR.Extras;
using System.IO;
using System.Linq;

public class ChoiceController : MonoBehaviour
{
	public enum DefaultPointer { left, right }

	public GameObject choicePrefab;
	public DisassemblyModelLoader disassemblyModelLoader;
	public SteamVR_LaserPointer leftPointer, rightPointer;
	public GameObject pagePrefab;
	public Vector3 defaultPosition;
	public Vector3 defaultRotation;
	public int choicesOnOnePage;
	public Text pageHead;
	public GameObject nextPageGo, previousPageGo;
	public Transform pageHolder;
	public string root;
	public float refreshDelay;
	public bool showNumbers;
	public DefaultPointer defaultPointer;

	private float lastRefresh;
	private List<Transform> pages;
	private int currentPage;
	private List<DisassemblyModel> models;
	string[] subdirectoryEntries;
	
	bool active;

	private void Start()
	{
		subdirectoryEntries = Directory.GetDirectories(root);
		LoadChoices();

		if (defaultPointer == DefaultPointer.left)
		{
			leftPointer.TurnLaserOn(true);
		}
		else
		{
			rightPointer.TurnLaserOn(true);
		}
	}

	private void LoadChoices()
	{
		pages = new List<Transform>();
		models = new List<DisassemblyModel>();

		if (pageHolder.childCount > 0)
		{
			foreach(Transform page in pageHolder)
			{
				Destroy(page.gameObject);
			}
		}

		int i = 0;
		foreach (string subdirectory in subdirectoryEntries)
		{
			string shortSubDirectory = subdirectory.Remove(0, root.Length);

			string fullPath = "Assets/Resources/" + shortSubDirectory + "/Parts.xml";
			if (!File.Exists(fullPath)) continue;

			DisassemblyModel model = new DisassemblyModel(shortSubDirectory, defaultPosition, defaultRotation);
			models.Add(model);

			int pageNumber = Mathf.FloorToInt((float)i / (float)choicesOnOnePage);
			GameObject setupGo = InstantiateChoice(pageNumber);

			if (showNumbers)
				setupGo.GetComponent<ChoiceSetup>().Setup(model, i + 1);
			else
				setupGo.GetComponent<ChoiceSetup>().Setup(model);

			Button button = setupGo.GetComponent<Button>();
			int test = i;
			button.onClick.AddListener(() => ChooseChoice(test));
			i++;
		}

		currentPage = 0;
		Restart();
	}

	private void Update()
	{
		if (active && lastRefresh + refreshDelay <= Time.time)
		{
			Refresh();
		}
	}

	public void Refresh()
	{
		string[] currentEntries = Directory.GetDirectories(root);

		if (!subdirectoryEntries.SequenceEqual(currentEntries))
		{
			subdirectoryEntries = currentEntries;
			LoadChoices();
		}

		lastRefresh = Time.time;
	}

	private void TurnPagesTo(int page)
	{
		if (page >= pages.Count) //page doesnt exist
		{
			Debug.LogWarning("Page Doesn't Exist!");
			return;
		}

		if (page == pages.Count - 1 || page == -1) //its the last page
		{
			nextPageGo.SetActive(false);
		}
		else
		{
			nextPageGo.SetActive(true);
		}

		if (page == 0 || page == -1) //its the first page
		{
			previousPageGo.SetActive(false);
		}
		else
		{
			previousPageGo.SetActive(true);
		}

		for (int i = 0; i < pages.Count; i++)
		{
			pages[i].gameObject.SetActive(i == page);
		}

		
		if (page != -1)
		{
			currentPage = page;

			pageHead.gameObject.SetActive(true);
			pageHead.text = "Page " + (page + 1);
		}
		else
		{
			active = false;
			pageHead.gameObject.SetActive(false);
		}

	}

	public void NextPage()
	{
		TurnPagesTo(currentPage + 1);
	}

	public void PreviousPage()
	{
		TurnPagesTo(currentPage - 1);
	}

	private GameObject InstantiateChoice(int page)
	{
		Transform pageTransform;

		if (page < pages.Count) //Page Exists
		{
			pageTransform = pages[page];
		}
		else
		{
			pageTransform = Instantiate(pagePrefab, pageHolder).transform;
			pages.Add(pageTransform);
		}

		return Instantiate(choicePrefab, pageTransform);
	}

	public void ChooseChoice(int which)
	{
		DisassemblyModel model = models[which];
		disassemblyModelLoader.LoadModel(model);

		TurnPointers(false);
		TurnPagesTo(-1);
	}

	public void Restart()
	{
		TurnPointers(true);
		TurnPagesTo(currentPage);
		active = true;
	}

	public void TurnPointers(bool on = true)
	{
		if (leftPointer.pointer != null)
			leftPointer.pointer.SetActive(on);
		leftPointer.enabled = on;

		if (rightPointer.pointer != null)
			rightPointer.pointer.SetActive(on);
		rightPointer.enabled = on;
	}
}
