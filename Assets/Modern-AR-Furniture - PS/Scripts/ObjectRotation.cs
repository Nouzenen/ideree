using UnityEngine;
using UnityEngine.EventSystems;

namespace ProjektSumperk
{
    /// <summary>
    /// AR дахь объектыг хуруугаараа эргүүлж, хоёр хурууны pinch-ээр томруулна.
    /// ✅ SetRotationEnabled() нэмэв — TapToPlace дуудна
    /// ✅ Хоёр хурууны масштаблалт нэмэв
    /// </summary>
    public class ObjectRotation : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 0.3f;
        [SerializeField] private float scaleSpeed    = 0.005f;
        [SerializeField] private float minScale      = 0.1f;
        [SerializeField] private float maxScale      = 5.0f;

        private bool  isRotating     = false;
        private bool  rotationActive = false;
        private Vector2 lastTouchPos;
        private float   lastPinchDist;

        private void Awake()
        {
            // Эхлэхдээ унтарсан байна — TapToPlace SetPos() дуудахад асна
            enabled = false;
        }

        /// <summary>TapToPlace-аас дуудагдана.</summary>
        public void SetRotationEnabled(bool value)
        {
            rotationActive = value;
        }

        private void Update()
        {
            if (!rotationActive) return;

            // --- Хоёр хуруу: pinch to scale ---
            if (Input.touchCount == 2)
            {
                Touch t0 = Input.GetTouch(0);
                Touch t1 = Input.GetTouch(1);

                float currentDist = Vector2.Distance(t0.position, t1.position);

                if (t0.phase == TouchPhase.Began || t1.phase == TouchPhase.Began)
                {
                    lastPinchDist = currentDist;
                }
                else
                {
                    float delta = currentDist - lastPinchDist;
                    float newScale = Mathf.Clamp(transform.localScale.x + delta * scaleSpeed, minScale, maxScale);
                    transform.localScale = Vector3.one * newScale;
                    lastPinchDist = currentDist;
                }
                return;
            }

            // --- Нэг хуруу: эргүүлэх ---
            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);

                if (EventSystem.current != null &&
                    EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    return;

                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        lastTouchPos = touch.position;
                        isRotating = true;
                        break;

                    case TouchPhase.Moved when isRotating:
                        float delta = touch.position.x - lastTouchPos.x;
                        transform.Rotate(Vector3.up, -delta * rotationSpeed, Space.World);
                        lastTouchPos = touch.position;
                        break;

                    case TouchPhase.Ended:
                    case TouchPhase.Cancelled:
                        isRotating = false;
                        break;
                }
                return;
            }

            // --- Mouse (Editor тест) ---
            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                    return;
                lastTouchPos = Input.mousePosition;
                isRotating = true;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                isRotating = false;
            }
            else if (isRotating && Input.GetMouseButton(0))
            {
                float delta = (float)Input.mousePosition.x - lastTouchPos.x;
                transform.Rotate(Vector3.up, -delta * rotationSpeed, Space.World);
                lastTouchPos = Input.mousePosition;
            }
        }
    }
}
