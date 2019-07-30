using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Valve.VR.InteractionSystem
{
	public class HolderController : MonoBehaviour
	{
		public GameObject startAttach;
		public float attachedColliderRadius;
		[HideInInspector]
		public bool isHoldingObject;
		public Sample.ButtonEffect buttonEffect;

		private Interactable interactable;
		private GameObject heldObject;
		private Interactable heldObjectInteractable;
		private Rigidbody heldObjectRigidbody;
		private Collider heldObjectCollider;
		private MachineRotator rotator;
		private Collider skipEnter;
		private SphereCollider myCollider;
		

		private void OnTriggerEnter(Collider other)
		{
			if (other == skipEnter)
			{
				skipEnter = null;
				return;
			}

			if (!isHoldingObject && other.CompareTag("Object"))
			{
				AttachObject(other.gameObject);
			}
		}

		private void Start()
		{
			rotator = GetComponent<MachineRotator>();
			myCollider = GetComponent<SphereCollider>();
			interactable = GetComponent<Interactable>();

			if (startAttach != null)
			{
				AttachObject(startAttach);
			}
			else
			{
				DetachObject();
			}
				
		}

		public void AttachObject(GameObject what)
		{
			// Meta
			if (isHoldingObject)
				DetachObject();

			isHoldingObject = true;
			heldObject = what;
			heldObjectInteractable = heldObject.GetComponent<Interactable>();
			heldObjectCollider = heldObject.GetComponent<Collider>();
			heldObjectRigidbody = heldObject.GetComponent<Rigidbody>();

			// The Object
			if (heldObjectInteractable.attachedToHand != null)
				heldObjectInteractable.attachedToHand.DetachObject(heldObject, true);
			heldObjectRigidbody.useGravity = false;
			heldObjectRigidbody.velocity = Vector3.zero;
			heldObjectRigidbody.angularVelocity = Vector3.zero;
			heldObjectCollider.enabled = false;
			heldObject.transform.localRotation = Quaternion.identity;
			heldObject.transform.parent = transform;
			heldObject.transform.localPosition = Vector3.zero;

			// The Machine
			myCollider.radius = attachedColliderRadius;
			interactable.highlightOnHover = true;
			buttonEffect.ColorSelf(Color.red);
			transform.localRotation = Quaternion.identity;
		}

		public void DetachObject()
		{
			// The Object
			if (heldObject != null)
			{
				heldObjectRigidbody.useGravity = true;
				skipEnter = heldObjectCollider;
				heldObjectCollider.enabled = true;
				heldObject.transform.parent = null;
				heldObject.transform.localRotation = transform.localRotation;
			}

			// The Machine
			rotator.Stop();

			interactable.highlightOnHover = false;
			buttonEffect.ColorSelf(Color.white);

			// Meta
			isHoldingObject = false;
			heldObject = null;
		}
	}
}
