using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;
using UnityEngine.EventSystems;

namespace ProjektSumperk
{
    [RequireComponent(typeof(ARRaycastManager))]
    public class TapToPlace : MonoBehaviour
    {
        [SerializeField] ARSession m_Session;
        public GameObject[] objectToPlace;
        private GameObject spawnedObject;
        private ARRaycastManager arRaycastManager;

        [Header("Lighting")]
        public GameObject sun;
        public Slider slider;

        [Header("UI")]
        public TMP_Text statusText;
        public GameObject setPossButton;

        private bool isSunRotating = false;
        private bool isPositionLocked = false;

        static List<ARRaycastHit> hits = new List<ARRaycastHit>();

        private void Awake()
        {
            arRaycastManager = GetComponent<ARRaycastManager>();
        }

        IEnumerator Start()
        {
            if (ARSession.state == ARSessionState.None ||
                ARSession.state == ARSessionState.CheckingAvailability)
            {
                yield return ARSession.CheckAvailability();
            }

            if (ARSession.state == ARSessionState.Unsupported)
            {
                if (statusText != null)
                {
                    statusText.gameObject.transform.parent.gameObject.SetActive(true);
                    statusText.text = "AR Core дэмжигдэхгүй байна!";
                }
            }
            else
            {
                m_Session.enabled = true;
            }
        }

        void Update()
        {
            if (isSunRotating) return;

            // ✅ Crash засав: touch байхгүй үед GetTouch(0) дуудахаас хамгаалав
            if (Input.touchCount == 0) return;

            Touch touch = Input.GetTouch(0);

            // ✅ UI дээр дарсан бол AR raycast хийхгүй
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                return;

            if (touch.phase != TouchPhase.Began && touch.phase != TouchPhase.Moved)
                return;

            if (!arRaycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
                return;

            var hitPose = hits[0].pose;

            if (spawnedObject == null)
            {
                // ✅ Index хязгаараас гарахаас хамгаалав
                int safeIndex = Mathf.Clamp(AssignData.index, 0, objectToPlace.Length - 1);
                spawnedObject = Instantiate(
                    objectToPlace[safeIndex],
                    hitPose.position,
                    objectToPlace[safeIndex].transform.rotation
                );

                if (setPossButton != null)
                    setPossButton.SetActive(true);
            }
            else if (!isPositionLocked)
            {
                spawnedObject.transform.position = hitPose.position;
            }
        }

        public void ChangeDayNight()
        {
            if (sun != null && slider != null)
                sun.transform.eulerAngles = new Vector3(slider.value, -30, 0);
        }

        public void SetPos()
        {
            isPositionLocked = true;
            if (spawnedObject != null)
                spawnedObject.GetComponent<ObjectRotation>()?.SetRotationEnabled(true);
        }

        public void UnlockPos()
        {
            isPositionLocked = false;
            if (spawnedObject != null)
                spawnedObject.GetComponent<ObjectRotation>()?.SetRotationEnabled(false);
        }

        public void RotateOn()  => isSunRotating = true;
        public void RotateOff() => isSunRotating = false;

        /// <summary>Одоогийн тавигдсан объектыг устгана.</summary>
        public void RemovePlacedObject()
        {
            if (spawnedObject != null)
            {
                Destroy(spawnedObject);
                spawnedObject = null;
                isPositionLocked = false;
                if (setPossButton != null)
                    setPossButton.SetActive(false);
            }
        }
    }
}
