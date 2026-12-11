using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Valve.VR.Extras;
using System.IO;
using System.Linq;
using Valve.VR.InteractionSystem;

public class ChoiceController : MonoBehaviour
{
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
	public float refreshDelay;
	public bool showNumbers;
	public GlobalHaptics globalHaptics;
	public GameObject backGround;
	public GameObject incorrectDirectoryGo;
	public TextFadeOut textFadeOut;
	public TextFadeOut incorrectTextFadeOut;
	[HideInInspector]
	public bool active;

	private float lastRefresh;
	private List<Transform> pages;
	private int currentPage;
	private List<DisassemblyModel> models;
	string[] subdirectoryEntries;

	private void Start()
	{
		Refresh();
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
			if (!File.Exists(subdirectory + @"\Parts.xml"))
			{
				continue;
			}

			DisassemblyModel model = new DisassemblyModel(subdirectory);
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

		if (pages.Count == 0)
		{
			IncorrectFolder();
			return;
		}

		currentPage = 0;
		textFadeOut.Blink();
		Restart(false);
	}

	private void Update()
	{
		if (active && lastRefresh + refreshDelay <= Time.time)
		{
			Refresh();
		}
	}

	private void IncorrectFolder()
	{
		incorrectTextFadeOut.Blink();
		TurnPagesTo(-1);
		active = true;
		lastRefresh = Time.time;
		subdirectoryEntries = null;
		incorrectDirectoryGo.SetActive(true);
	}

	public void Refresh()
	{
		string currentPath = PlayerPrefs.GetString("assemblyFolder");

		if (!Directory.Exists(currentPath))
		{
			IncorrectFolder();
			return;
		}

		string[] currentEntries = Directory.GetDirectories(currentPath);

		if (currentEntries.Length == 0)
		{
			IncorrectFolder();
			return;
		}

		if (subdirectoryEntries != null && subdirectoryEntries.SequenceEqual(currentEntries))
			return;

		subdirectoryEntries = currentEntries;
		LoadChoices();

		lastRefresh = Time.time;
	}

	private void TurnPagesTo(int page)
	{
		if (pages != null)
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
		}

		
		if (page != -1)
		{
			currentPage = page;

			backGround.gameObject.SetActive(true);
			pageHead.gameObject.SetActive(true);
			pageHead.text = "Page " + (page + 1);
		}
		else
		{
			active = false;
			pageHead.gameObject.SetActive(false);
			backGround.gameObject.SetActive(false);
			nextPageGo.SetActive(false);
			previousPageGo.SetActive(false);
		}

		if(pages != null && pages.Count == 1)
		{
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
		Haptics();
		DisassemblyModel model = models[which];
		disassemblyModelLoader.LoadModel(model);

		TurnPointers(false);
		TurnPagesTo(-1);
		TutorialState.wantedTutorialState = TutorialStates.modelAttaching;
	}

	private void Haptics()
	{
		globalHaptics.Trigger(0.5f, 100, 1);
	}

	public void Restart(bool haptic = true)
	{
		incorrectDirectoryGo.SetActive(false);
		if (haptic)
			Haptics();
		TurnPointers(true);
		TurnPagesTo(currentPage);
		active = true;
	}

	public void TurnPointers(bool on = true)
	{
		if (leftPointer.pointer != null)
			leftPointer.pointer.SetActive(on);
		leftPointer.enabled = on;
		OriginalController originalControllerLeft = leftPointer.GetComponentInChildren<OriginalController>();
		if (originalControllerLeft != null)
			originalControllerLeft.PointerDown = !on;

		if (rightPointer.pointer != null)
			rightPointer.pointer.SetActive(on);
		rightPointer.enabled = on;
		OriginalController originalControllerRight = rightPointer.GetComponentInChildren<OriginalController>();
		if (originalControllerRight != null)
			originalControllerRight.PointerDown = !on;
	}
}
