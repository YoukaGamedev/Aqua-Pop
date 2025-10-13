using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/*
  07.03.2021
 */
namespace Mkey
{
	public class DelayActionComponent : MonoBehaviour
	{
		[SerializeField]
		private float delayTime = 1f;
		[SerializeField]
		private UnityEvent DelayEvent;
		
		#region regular
		private IEnumerator Start()
		{
			Validate();
			yield return new WaitForSeconds(delayTime);
			DelayEvent?.Invoke();
		}
		
		private void OnValidate()
        {
			Validate();
        }
        #endregion regular

        private void Validate()
        {
			delayTime = Mathf.Max(0, delayTime);
		}
    }
}
