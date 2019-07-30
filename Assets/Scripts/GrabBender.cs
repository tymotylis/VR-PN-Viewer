using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Valve.VR.InteractionSystem
{
	[RequireComponent(typeof(Interactable), typeof(BendingController))]
	public class GrabBender : MonoBehaviour
	{

		private BendingController bendingController;
		public Vector3 gotoPosition;

		private void Start()
		{
			bendingController = GetComponent<BendingController>();
		}

		private void Update()
		{
			if (!bendingController.isBent && bendingController.finishedAction)
			{
				transform.position = gotoPosition;
			}
		}

		protected Hand.AttachmentFlags attachmentFlags = Hand.AttachmentFlags.DetachFromOtherHand;

		protected virtual void HandHoverUpdate(Hand hand)
		{
			GrabTypes startingGrabType = hand.GetGrabStarting();

			if (startingGrabType != GrabTypes.None)
			{
				hand.AttachObject(gameObject, startingGrabType, attachmentFlags);
			}
		}

		protected virtual void HandAttachedUpdate(Hand hand)
		{
			if (hand.IsGrabEnding(gameObject))
			{
				hand.DetachObject(gameObject);
			}
		}

		protected virtual void OnAttachedToHand(Hand hand)
		{
			bendingController.isBent = false;
			bendingController.finishedAction = false;
		}

		protected virtual void OnDetachedFromHand(Hand hand)
		{
			//bendingController.isBent = false;
		}

	}
}
