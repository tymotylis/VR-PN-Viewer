//======= Copyright (c) Valve Corporation, All rights reserved. ===============

using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using System;

namespace Valve.VR.InteractionSystem.Sample
{
    public class ButtonEffect : MonoBehaviour
    {
		public Color upColor;
		public Color downColor;

		private void Awake()
		{
			ColorSelf(upColor);
		}

		public void OnButtonDown(Hand fromHand)
        {
            fromHand.TriggerHapticPulse(1000);
			ColorSelf(downColor);
		}

        public void OnButtonUp(Hand fromHand)
        {
			ColorSelf(upColor);
		}

        public void ColorSelf(Color newColor)
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            for (int rendererIndex = 0; rendererIndex < renderers.Length; rendererIndex++)
            {
                renderers[rendererIndex].material.color = newColor;
            }
        }
    }
}