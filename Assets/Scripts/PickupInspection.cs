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

		public float lerpTime;
		[HideInInspector]
		public PartHighlighter partHighlighter;
		public Mesh baseMesh, changeMesh;
		[HideInInspector]
		public Color currentColor;
		[HideInInspector]
		public Vector3 origin;
		public MeshFilter MeshFilter
		{
			get
			{
				if (meshFilter == null)
					meshFilter = transform.GetChild(0).gameObject.GetComponent<MeshFilter>();
				return meshFilter;
			}
		}
		public MeshRenderer MeshRenderer
		{
			get
			{
				if (meshRenderer == null)
					meshRenderer = transform.GetChild(0).gameObject.GetComponent<MeshRenderer>();
				return meshRenderer;
			}
		}
		public SkinnedMeshRenderer SkinnedMeshRenderer
		{
			get
			{
				if (skinnedMeshRenderer == null)
					skinnedMeshRenderer = transform.GetChild(0).gameObject.GetComponent<SkinnedMeshRenderer>();
				return skinnedMeshRenderer;
			}
		}
		public float volume;

		bool handSwitch;
		Hand currentHand;
		private MeshFilter meshFilter;
		private MeshRenderer meshRenderer;
		private SkinnedMeshRenderer skinnedMeshRenderer;
		PartInfo partInfo;
		TooltipSetup currentTooltip;
		SteamVR_Behaviour_Boolean steamVR_Behaviour_Boolean;
		BendingController bendingController;
		private float velocity;
		private Vector3 _position;

		void Start()
		{
			steamVR_Behaviour_Boolean = GetComponent<SteamVR_Behaviour_Boolean>();
			bendingController = GetComponent<BendingController>();
			handSwitch = false;
			partInfo = GetComponent<PartInfo>();

			TurnBehaviourBoolean(false);
			//steamVR_Behaviour_Boolean = GetComponent<SteamVR_Behaviour_Boolean>();
		}

		public void ChangeMaterial(Color color, Material material = null)
		{
			
			GameObject child = transform.GetChild(0).gameObject;

			MeshRenderer meshRenderer = MeshRenderer;
			SkinnedMeshRenderer skinnedMeshRenderer = SkinnedMeshRenderer;

			Color defaultColor = new Color(0, 0, 1, 1);
			bool retainColor = color == defaultColor;

			if (!retainColor)
				currentColor = color;

			if (meshRenderer != null && meshRenderer.enabled)
			{
				if (material != null)
					meshRenderer.material = material;
				meshRenderer.material.color = retainColor ? currentColor : color;
			}
			else if (skinnedMeshRenderer != null && skinnedMeshRenderer.enabled)
			{
				if (material != null)
					skinnedMeshRenderer.sharedMaterial = material;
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

		public Bounds LoadRenderer(bool bendable)
		{
			GameObject child = transform.GetChild(0).gameObject;

			if (!bendable)
			{
				meshRenderer = MeshRenderer;
				meshFilter = MeshFilter;
				SkinnedMeshRenderer skinnedMeshRenderer = SkinnedMeshRenderer;
				Material material = null;

					

				if (meshRenderer != null && meshFilter != null) return meshFilter.mesh.bounds;

				if (skinnedMeshRenderer != null)
				{
					material = skinnedMeshRenderer.material;
					Destroy(skinnedMeshRenderer);
					skinnedMeshRenderer.enabled = false;
				}

				meshRenderer = child.AddComponent<MeshRenderer>();
				meshFilter = child.AddComponent<MeshFilter>();
				if (material != null)
					meshRenderer.material = material;
				meshFilter.mesh = baseMesh;

				return baseMesh.bounds;
				//
				//meshRenderer.receiveShadows = false;
				//meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

			}
			else
			{
				meshRenderer = MeshRenderer;
				meshFilter = MeshFilter;
				SkinnedMeshRenderer skinnedMeshRenderer = SkinnedMeshRenderer;
				Material material = null;

				if (skinnedMeshRenderer != null) return skinnedMeshRenderer.sharedMesh.bounds;

				if (meshRenderer != null && meshFilter != null)
				{
					material = meshRenderer.material;
					Destroy(meshRenderer);
					meshRenderer.enabled = false;
					Destroy(meshFilter);
				}

				skinnedMeshRenderer = child.AddComponent<SkinnedMeshRenderer>();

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

				return skinnedMeshRenderer.bounds;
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
			if(!bendingController.finishedAction)
			{
				hand.TriggerHapticPulse(0.1f, 100, 0.1f);
				TutorialState.wantedTutorialState = TutorialStates.Finished;
			}
				
			if (hand.IsGrabEnding(gameObject) || partHighlighter.inspectionType == InspectionType.ModelInspection)
			{
				hand.DetachObject(gameObject, restoreOriginalParent);
			}

			/*
			Vector3 position = transform.position;
			if (_position != Vector3.zero)
				velocity = Vector3.Distance(position, _position);
			_position = position;

			
			float strenght = Mathf.Clamp(volume * 100, 0, 1) * Mathf.Clamp(velocity * 10, 0, 1);
			
			if (strenght > 0.01f)
				hand.TriggerHapticPulse(0.1f, 100, strenght);*/
		}


		protected virtual void OnAttachedToHand(Hand hand)
		{
			if (partInfo.disassemblyPart.PartType == DisassemblyPartType.UnfoldableSheetMetal)
				TutorialState.wantedTutorialState = TutorialStates.partUnfolding;

			gameObject.transform.GetChild(0).gameObject.layer = hand.handType == SteamVR_Input_Sources.LeftHand ? 10 : 11;

			LoadRenderer(true);
			StopCoroutine("LerpToOrigin()");
			currentTooltip = hand.transform.GetComponentInChildren<TooltipSetup>();
			currentTooltip.Show(partInfo.disassemblyPart);

			Collider colliderToAvoid = hand.AttachedObjects[hand.AttachedObjects.Count - 1].attachedObject.GetComponent<Collider>();
			currentTooltip.AvoidCollider();

			ChangeMaterial(currentColor, partHighlighter.highlight);

			TurnBehaviourBoolean(true, hand);

			currentHand = hand;
		}

		protected virtual void OnDetachedFromHand(Hand hand)
		{
			gameObject.transform.GetChild(0).gameObject.layer = 13;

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

			if (partHighlighter.inspectionType == InspectionType.PartInspection)
				this.ChangeMaterial(currentColor, partHighlighter.notHighlight);

			StartCoroutine(LerpToOrigin(origin, Quaternion.identity));

			currentHand = null;
		}

		public void PrepareForDisable()
		{
			StopCoroutine("LerpToOrigin()");
			if (currentHand != null)
				currentHand.DetachObject(gameObject, restoreOriginalParent);

			transform.localPosition = origin;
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
				t += Time.deltaTime / lerpTime;

				transform.localPosition = Vector3.Lerp(startPosition, endPosition, t);
				transform.localRotation = Quaternion.Lerp(startRotation, endRotation, t);

				yield return new WaitForEndOfFrame();
			}
		}
	}

}
