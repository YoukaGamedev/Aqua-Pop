using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Mkey
{
    public class CannonControl : MonoBehaviour
    {
        [SerializeField]
        private BubblesShooter bubblesShooter;

        private Vector3 touchPositionW;
        private bool canUpdate = true;

        [SerializeField]
        private float shootFriezeTime = 0.5f;

        void Start()
        {
            if (bubblesShooter) bubblesShooter.ShootEvent += ShootEventHandler;
        }

        private void OnDestroy()
        {
            if (bubblesShooter) bubblesShooter.ShootEvent += ShootEventHandler;
        }

        private void ShootEventHandler()
        {
            canUpdate = false;
            TweenExt.DelayAction(gameObject, shootFriezeTime, ()=> { canUpdate = true; });
        }

        void Update()
        {
            if (!canUpdate) return;

            if (GameBoard.GMode != GameMode.Play) return;

            if (TouchPad.Instance.IsTouched && BubblesShooter.Instance.TouchInRange())
            {
                touchPositionW = TouchPad.Instance.GetWorldTouchPos();
                touchPositionW = new Vector3(touchPositionW.x, touchPositionW.y, transform.position.z);

                // transform.up = touchPositionW - transform.position;
                transform.up = Vector3.Lerp(transform.up, touchPositionW - transform.position, 30f * Time.deltaTime);  // not work on mobile

            }
            else
            {
                // transform.up = Vector3.up;
                transform.up = Vector3.Lerp(transform.up, Vector3.up, 10f * Time.deltaTime);
            }
        }
    }
}