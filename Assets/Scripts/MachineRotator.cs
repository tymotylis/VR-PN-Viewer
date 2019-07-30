using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Valve.VR.InteractionSystem
{
	[RequireComponent(typeof(VelocityEstimator))]
	public class MachineRotator : MonoBehaviour
	{
		public ushort hapticUnitPerRotationAngle;
		public float slowDownTime;
		public float constraintStep = 90;
		public float constraintSnapDistance = 10;
		public float angularDrag;
		public float speed;
		public bool snapToConstraints;

		private Rigidbody rb;
		private Quaternion startObjectRotation;
		private Quaternion startHandDirection;
		private Quaternion startHandRotation;
		private Vector3 velocityEstimation;
		private bool attached;
		private VelocityEstimator velocityEstimator;

		protected Hand.AttachmentFlags attachmentFlags = Hand.AttachmentFlags.DetachFromOtherHand;


		private void Start()
		{
			velocityEstimator = GetComponent<VelocityEstimator>();
			rb = GetComponent<Rigidbody>();	
		}

		public void Stop()
		{
			rb.angularVelocity = Vector3.zero;
			transform.localRotation = Quaternion.identity;
		}

		protected virtual void HandHoverUpdate(Hand hand)
		{

			GrabTypes startingGrabType = hand.GetGrabStarting();

			if (startingGrabType != GrabTypes.None)
			{
				hand.AttachObject(gameObject, startingGrabType, attachmentFlags);
			}
		}

		protected virtual void OnAttachedToHand(Hand hand)
		{
			attached = true;

			startObjectRotation = transform.rotation;
			startHandDirection = Quaternion.LookRotation((hand.transform.position - transform.position).normalized);
			startHandRotation = hand.transform.rotation;

			velocityEstimator.BeginEstimatingVelocity();
		}

		protected virtual void HandAttachedUpdate(Hand hand)
		{
			Quaternion currentHandDirection = Quaternion.LookRotation((hand.transform.position - transform.position).normalized);
			Quaternion directionRotation = (currentHandDirection * Quaternion.Inverse(startHandDirection));
			directionRotation = Quaternion.Euler(directionRotation.eulerAngles * speed);
			directionRotation = Quaternion.Euler(0, directionRotation.eulerAngles.y, 0);
			Quaternion unsnappedRotation = directionRotation * startObjectRotation;

			//Quaternion snappedRotation = SnapRotation(unsnappedRotation, snapType);

			// Haptics
			//RotationBasedHaptics(hand, snappedRotation, transform.localRotation);

			
			transform.localRotation = unsnappedRotation;

			if (hand.IsGrabEnding(gameObject))
			{
				hand.DetachObject(gameObject);
			}
		}

		private Quaternion SnapRotation(Quaternion unsnappedRotation)
		{
			Vector3 unsnappedVectorRotation = unsnappedRotation.eulerAngles;

			float x = Mathf.RoundToInt(unsnappedVectorRotation.x / 90f) * 90f;
			float y = Mathf.RoundToInt(unsnappedVectorRotation.y / 90f) * 90f;
			float z = Mathf.RoundToInt(unsnappedVectorRotation.z / 90f) * 90f;

			Quaternion snappedRotation = Quaternion.Euler(x, y, z);
			return snappedRotation;
		}

		private void RotationBasedHaptics(Hand hand, Quaternion rotation1, Quaternion rotation2)
		{
			Quaternion rotationChange = rotation1 * Quaternion.Inverse(rotation2);

			float forceMagnitude = Quaternion.Angle(Quaternion.identity, rotationChange);
			float haptic = forceMagnitude * hapticUnitPerRotationAngle;

			if (haptic > 1)
				hand.TriggerHapticPulse((ushort)haptic);
		}

		protected virtual void OnDetachedFromHand(Hand hand)
		{
			attached = false;

			if (snapToConstraints)
				transform.rotation = SnapRotation(transform.rotation);

			/*
			float velocity = (velocityEstimation * Time.fixedDeltaTime).magnitude;
			float drag = angularDrag * Time.fixedDeltaTime;
			Vector3 fullChange = velocityEstimation * (0.5f * velocity + ((velocity * velocity) / (2f * drag)));
			Debug.Log("Estimated Final: " + (transform.localRotation * Quaternion.Euler(fullChange)).eulerAngles);*/
		}

		private void FixedUpdate()
		{
			if (!attached)
			{
				Vector3 rotation = velocityEstimation * Time.fixedDeltaTime;
				transform.localRotation = Quaternion.Euler(rotation) * transform.localRotation;

				velocityEstimation -= velocityEstimation * angularDrag * Time.fixedDeltaTime;
			}
		}
	}
}
