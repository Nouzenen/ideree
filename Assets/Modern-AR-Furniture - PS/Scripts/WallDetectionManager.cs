using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;

namespace ProjektSumperk
{
    /// <summary>
    /// Хана илрүүлэлтийг удирддаг класс.
    /// ARPlaneManager-тай хамтран ажиллаж хана илрэх үед хэрэглэгчид мэдэгдэнэ.
    /// </summary>
    public class WallDetectionManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ARPlaneManager arPlaneManager;
        [SerializeField] private TapToPlace tapToPlace;

        [Header("UI Elements")]
        [Tooltip("Хана хайж байгааг мэдэгдэх текст")]
        [SerializeField] private TMP_Text statusText;
        [Tooltip("Хана илэрсэн үед харагдах панел")]
        [SerializeField] private GameObject wallFoundPanel;
        [Tooltip("Горим солих товч дээрх текст")]
        [SerializeField] private TMP_Text modeButtonText;

        [Header("Settings")]
        [Tooltip("Хана гэж үзэх minimum талбай (м²)")]
        [SerializeField] private float minWallArea = 0.3f;

        private int detectedWallCount = 0;
        private bool isWallMode = false;

        private void OnEnable()
        {
            if (arPlaneManager != null)
                arPlaneManager.planesChanged += OnPlanesChanged;
        }

        private void OnDisable()
        {
            if (arPlaneManager != null)
                arPlaneManager.planesChanged -= OnPlanesChanged;
        }

        private void Start()
        {
            // Эхлэлтэд UI шинэчлэнэ
            UpdateUI();
        }

        /// <summary>
        /// Хавтгай өөрчлөгдөх үед дуудагдана (ARPlaneManager event)
        /// </summary>
        private void OnPlanesChanged(ARPlanesChangedEventArgs args)
        {
            // Шинэ хавтгай нэмэгдсэн
            foreach (var plane in args.added)
            {
                if (IsWall(plane))
                {
                    detectedWallCount++;
                    Debug.Log($"Шинэ хана илэрлээ! Нийт: {detectedWallCount}, Байршил: {plane.transform.position}");
                }
            }

            // Хавтгай устгагдсан
            foreach (var plane in args.removed)
            {
                if (IsWall(plane))
                {
                    detectedWallCount = Mathf.Max(0, detectedWallCount - 1);
                }
            }

            UpdateUI();
        }

        /// <summary>
        /// Тухайн ARPlane нь хана мөн эсэхийг шалгана
        /// </summary>
        private bool IsWall(ARPlane plane)
        {
            if (plane.alignment != PlaneAlignment.Vertical)
                return false;

            // Хэмжээг шалгана — жижиг хавтгайг хана гэж үзэхгүй
            float area = plane.size.x * plane.size.y;
            return area >= minWallArea;
        }

        /// <summary>
        /// Горим солих товч — шал/хана хооронд
        /// </summary>
        public void ToggleWallMode()
        {
            isWallMode = !isWallMode;

            if (tapToPlace != null)
                tapToPlace.SetPlacementMode(isWallMode);

            // ARPlaneManager-г шинэчлэнэ
            if (arPlaneManager != null)
            {
                arPlaneManager.requestedDetectionMode = isWallMode
                    ? PlaneDetectionMode.Vertical
                    : PlaneDetectionMode.Horizontal;
            }

            detectedWallCount = 0;
            UpdateUI();
        }

        /// <summary>
        /// UI-г одоогийн горим болон илрүүлэлтийн дагуу шинэчлэнэ
        /// </summary>
        private void UpdateUI()
        {
            // Горим товчны текст
            if (modeButtonText != null)
                modeButtonText.text = isWallMode ? "🪑 Шал горим" : "🖼 Хана горим";

            if (!isWallMode)
            {
                // Шал горим
                if (statusText != null)
                    statusText.text = "Шалны хавтгай хайж байна...";
                if (wallFoundPanel != null)
                    wallFoundPanel.SetActive(false);
                return;
            }

            // Хана горим
            if (detectedWallCount == 0)
            {
                if (statusText != null)
                    statusText.text = "📷 Хана руу камераа чигл үүлээрэй";
                if (wallFoundPanel != null)
                    wallFoundPanel.SetActive(false);
            }
            else
            {
                if (statusText != null)
                    statusText.text = $"✅ {detectedWallCount} хана илэрлээ! Хана дээр дарна уу";
                if (wallFoundPanel != null)
                    wallFoundPanel.SetActive(true);
            }
        }

        /// <summary>
        /// Илэрсэн ханануудын тоог буцаана
        /// </summary>
        public int GetDetectedWallCount() => detectedWallCount;

        /// <summary>
        /// Одоо хана горим идэвхтэй эсэхийг буцаана
        /// </summary>
        public bool IsWallModeActive() => isWallMode;
    }
}
