using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Valve.VR.InteractionSystem
{
	[RequireComponent(typeof(VelocityEstimator))]
	public class MachineRotator : MonoBehaviour
	{
		public ushort hapticFrequencyMultiplier;
		public float slowDownTime;
		public float constraintStep = 90;
		public float constraintSnapDistance = 10;
		public float angularDrag;
		public float speed;
		public bool snapToConstraints;
		public float releaseSpeedMultiplier;
		public float currentMeshSize;
		public float hapticUnitPerMetricUnit;

		private Rigidbody rb;
		private Quaternion startObjectRotation;
		private Quaternion startHandDirection;
		private Quaternion startHandRotation;
		private Vector3 velocityEstimation;
		private bool attached;
		private VelocityEstimator velocityEstimator;
		private float t;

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
			TutorialState.wantedTutorialState = TutorialStates.modelRotating;

			startObjectRotation = transform.rotation;
			startHandDirection = Quaternion.LookRotation((hand.transform.position - transform.position).normalized);
			startHandRotation = hand.transform.rotation;

			velocityEstimator.BeginEstimatingVelocity();
		}

		protected virtual void HandAttachedUpdate(Hand hand)
		{

			Quaternion currentHandDirection = Quaternion.LookRotation((hand.transform.position - transform.position).normalized);
			Quaternion directionRotation = (currentHandDirection * Quaternion.Inverse(startHandDirection));

			float angles = directionRotation.eulerAngles.y ;
			if (angles > 180)
			{
				angles = angles - 360;
			}

			angles *= speed;

			if (Mathf.Abs(angles) >= 40)
			{
				TutorialState.wantedTutorialState = TutorialStates.modeSwitching;
			}
			directionRotation = Quaternion.Euler(0, angles, 0);

			Quaternion unsnappedRotation = directionRotation * startObjectRotation;

			//Quaternion snappedRotation = SnapRotation(unsnappedRotation, snapType);

			// Haptics
			RotationBasedHaptics(hand, unsnappedRotation, transform.localRotation);

			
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
			float strength = Mathf.Clamp(forceMagnitude * currentMeshSize / 100, 0, 1);

			if (strength > 0.01)
				hand.TriggerHapticPulse(0.1f, 100, strength); //time, speed 0-200, weight 0-1
		}

		protected virtual void OnDetachedFromHand(Hand hand)
		{
			attached = false;

			if (snapToConstraints)
				transform.rotation = SnapRotation(transform.rotation);

			velocityEstimator.FinishEstimatingVelocity();
			velocityEstimation = velocityEstimator.GetAngularVelocityEstimate();
			t = 1;

			//float velocity = (velocityEstimation * Time.fixedDeltaTime).magnitude;
			//float drag = angularDrag * Time.fixedDeltaTime;
			//Vector3 fullChange = velocityEstimation * (0.5f * velocity + ((velocity * velocity) / (2f * drag)));
			//Debug.Log("Estimated Final: " + (transform.localRotation * Quaternion.Euler(fullChange)).eulerAngles);
		}

		private void FixedUpdate()
		{
			if (!attached)
			{
				if (t > 0)
				{
					Vector3 rotation = (velocityEstimation * t) * Time.fixedDeltaTime * releaseSpeedMultiplier;
					transform.localRotation = Quaternion.Euler(rotation) * transform.localRotation;

					t -= angularDrag * Time.fixedDeltaTime;

					if (t < 0)
						t = 0;
				}
				
			}
		}
	}
}
