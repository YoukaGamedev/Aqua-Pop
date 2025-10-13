using UnityEngine;
using System.Collections;

namespace Mkey
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField]
        private  float speed = 1f;

        private Transform player;
        private Camera m_camera;
        private float targetX;
        private Vector3 position;
        private bool canUpdate = false;

        #region regular
        void Awake()
        {
        }

        IEnumerator Start()
        {
            while (!player)
            {
                PlayerController playerController = FindAnyObjectByType<PlayerController>();
                if (playerController) player = playerController.transform;
                m_camera = GetComponent<Camera>();
                yield return new WaitForEndOfFrame();
            }
            canUpdate = true;
        }


        void LateUpdate()
        {
            if (!canUpdate) return;
            position = transform.position;
            if (!player)
            {
                return;
            }
            targetX = Mathf.Lerp(position.x, player.position.x, speed * Time.deltaTime);
            transform.position = new Vector3(targetX, position.y, position.z);
        }
        #endregion regular 
    }
}