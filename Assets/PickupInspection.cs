using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem.Sample;

namespace Valve.VR.InteractionSystem
{
	[RequireComponent(typeof(Interactable))]
	public class PickupInspection : MonoBehaviour
	{
		[Tooltip("The flags used to attach this object to the hand.")]
		public Hand.AttachmentFlags attachmentFlags = Hand.AttachmentFlags.ParentToHand | Hand.AttachmentFlags.DetachFromOtherHand | Hand.AttachmentFlags.TurnOnKinematic;
		public Transform attachmentOffset;
		[Tooltip("When detaching the object, should it return to its original parent?")]
		public bool restoreOriginalParent = false;

		public float lerpTimePerMeter;
		[HideInInspector]
		public PartHighlighter partHighlighter;
		public Mesh baseMesh, changeMesh;
		[HideInInspector]
		public Color currentColor;

		bool handSwitch;
		Hand currentHand;
		MeshFilter meshFilter;
		MeshRenderer meshRenderer;
		PartInfo partInfo;
		TooltipSetup currentTooltip;
		SteamVR_Behaviour_Boolean steamVR_Behaviour_Boolean;
		BendingController bendingController;

		void Start()
		{
			steamVR_Behaviour_Boolean = GetComponent<SteamVR_Behaviour_Boolean>();
			bendingController = GetComponent<BendingController>();

			handSwitch = false;
			meshFilter = GetComponent<MeshFilter>();
			meshRenderer = GetComponent<MeshRenderer>();
			partInfo = GetComponent<PartInfo>();

			TurnBehaviourBoolean(false);
			//steamVR_Behaviour_Boolean = GetComponent<SteamVR_Behaviour_Boolean>();
		}

		public void ChangeMaterial(Color color, Material material = null)
		{
			MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
			SkinnedMeshRenderer skinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();

			Color defaultColor = new Color(0, 0, 1, 1);
			bool retainColor = color == defaultColor;

			if (!retainColor)
				currentColor = color;

			if (meshRenderer != null)
			{
				if (material != null)
					meshRenderer.material = material;
				meshRenderer.material.color = retainColor ? currentColor : color;
			}
			else if (skinnedMeshRenderer != null)
			{
				if (material != null)
					skinnedMeshRenderer.material = material;
				skinnedMeshRenderer.material.color = retainColor ? currentColor : color;
			}
			else
			{
				Debug.LogWarning("No material compatible component found!");
			}
		}

		private void TurnBehaviourBoolean(bool on, Hand hand = null)
		{
			

			if (steamVR_Behaviour_Boolean == null || (on && hand == null))
			{
				Debug.LogWarning("Error!");
				return;
			}

			if (on)	steamVR_Behaviour_Boolean.inputSource = hand.handType;

			steamVR_Behaviour_Boolean.enabled = on;
		}

		public void LoadRenderer(bool bendable)
		{
			if (!bendable)
			{
				MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
				MeshFilter meshFilter = GetComponent<MeshFilter>();
				SkinnedMeshRenderer skinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
				Material material = null;

					

				if (meshRenderer != null && meshFilter != null) return;

				if (skinnedMeshRenderer != null)
				{
					material = skinnedMeshRenderer.material;
					Destroy(skinnedMeshRenderer);
				}

				meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshFilter = gameObject.AddComponent<MeshFilter>();
				if (material != null)
					meshRenderer.material = material;
				meshFilter.mesh = baseMesh;
			}
			else
			{
				MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
				MeshFilter meshFilter = GetComponent<MeshFilter>();
				SkinnedMeshRenderer skinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
				Material material = null;

				if (skinnedMeshRenderer != null) return;

				if (meshRenderer != null && meshFilter != null)
				{
					material = meshRenderer.material;
					Destroy(meshRenderer);
					Destroy(meshFilter);
				}

				skinnedMeshRenderer = gameObject.AddComponent<SkinnedMeshRenderer>();

				if (material != null)
					skinnedMeshRenderer.material = material;
				skinnedMeshRenderer.sharedMesh = baseMesh;
				CombineToBlendShapes combineToBlendShapes = GetComponent<CombineToBlendShapes>();
				combineToBlendShapes.baseMesh = baseMesh;

				if (changeMesh != null)
				{
					combineToBlendShapes.changeMesh = changeMesh;
					combineToBlendShapes.Execute();
				}
				else if (partInfo.disassemblyPart.PartType == DisassemblyPartType.UnfoldableSheetMetal)
				{
					Debug.LogWarning("No Unfold Part Found, Despite Type being UnfoldableSheetMetal!");
				}
				
			}
		}

		protected virtual void HandHoverUpdate(Hand hand)
		{
			GrabTypes startingGrabType = hand.GetGrabStarting();

			if (startingGrabType != GrabTypes.None)
			{
				handSwitch = true;
				hand.AttachObject(gameObject, startingGrabType, attachmentFlags, attachmentOffset);
				handSwitch = false;
			}
		}

		private void OnDestroy()
		{
			if (currentTooltip != null)
				currentTooltip.Hide();
		}

		protected virtual void HandAttachedUpdate(Hand hand)
		{
			if (hand.IsGrabEnding(gameObject) || partHighlighter.inspectionType == PartHighlighter.InspectionType.ModelInspection)
			{
				hand.DetachObject(gameObject, restoreOriginalParent);
			}
		}

		protected virtual void OnAttachedToHand(Hand hand)
		{
			gameObject.layer = hand.handType == SteamVR_Input_Sources.LeftHand ? 10 : 11;

			LoadRenderer(true);
			StopCoroutine("LerpToOrigin()");
			currentTooltip = hand.transform.GetComponentInChildren<TooltipSetup>();
			currentTooltip.Show(partInfo.disassemblyPart);

			Collider colliderToAvoid = hand.AttachedObjects[hand.AttachedObjects.Count - 1].attachedObject.GetComponent<Collider>();
			currentTooltip.AvoidCollider();

			partHighlighter.HighlightParts(partInfo.disassemblyPart.ID, hand, partInfo);

			TurnBehaviourBoolean(true, hand);

			currentHand = hand;
		}

		protected virtual void OnDetachedFromHand(Hand hand)
		{
			gameObject.layer = 0;

			if (!handSwitch)
				LoadRenderer(false);
			else
				bendingController.ChangeBendState(true);

			TurnBehaviourBoolean(false, hand);

			hand.GetComponentInChildren<TooltipSetup>().Hide();

			if (transform.parent == null)
			{
				Destroy(gameObject);
				return;
			}

			transform.parent.gameObject.GetComponent<PartHighlighter>().DeHighlightParts(hand);

			StartCoroutine(LerpToOrigin(Vector3.zero, Quaternion.identity));

			currentHand = null;
		}

		public void PrepareForDisable()
		{
			StopCoroutine("LerpToOrigin()");
			if (currentHand != null)
				currentHand.DetachObject(gameObject, restoreOriginalParent);

			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
		}

		private IEnumerator LerpToOrigin(Vector3 endPosition, Quaternion endRotation)
		{
			float t = 0;
			Vector3 startPosition = transform.localPosition;
			Quaternion startRotation = transform.localRotation;
			float distance = Vector3.Distance(startPosition, endPosition);

			while (t < 1)
			{
				t += Time.deltaTime / (lerpTimePerMeter * distance * 0.001f);

				transform.localPosition = Vector3.Lerp(startPosition, endPosition, t);
				transform.localRotation = Quaternion.Lerp(startRotation, endRotation, t);

				yield return new WaitForEndOfFrame();
			}
		}
	}

}
