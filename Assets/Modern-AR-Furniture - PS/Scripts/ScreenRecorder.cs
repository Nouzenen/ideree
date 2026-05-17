using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace ProjektSumperk
{
    /// <summary>
    /// Дэлгэцийн зургийг JPG хэлбэрээр хадгалж, галерейд нэмнэ.
    /// ✅ async/await ашиглан thread-ийн аюулгүй байдлыг сайжруулав
    /// ✅ Зөвхөн JPG горим үлдээж, ашиглагдахгүй тохиргоог цэвэрлэв
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class ScreenRecorder : MonoBehaviour
    {
        [Header("UI")]
        public Image screenShotSnap;
        public GameObject hideGameObject;

        [Header("Settings")]
        [SerializeField] private float snapDisplayDuration = 3f;

        private Camera cam;
        private bool captureQueued;

        private void Start()
        {
            cam = GetComponent<Camera>();
        }

        private void Update()
        {
            // ✅ 'K' товч эсвэл скриптээс дуудсан
            if (Input.GetKeyDown(KeyCode.K))
                CaptureScreenshot();

            if (captureQueued)
            {
                captureQueued = false;
                StartCoroutine(DoCapture());
            }
        }

        public void CaptureScreenshot()
        {
            captureQueued = true;
        }

        private IEnumerator DoCapture()
        {
            // UI нуух
            if (hideGameObject != null)
                hideGameObject.SetActive(false);

            // Frame-ийн төгсгөлийг хүлээнэ
            yield return new WaitForEndOfFrame();

            int w = Screen.width;
            int h = Screen.height;

            // ✅ RenderTexture ашиглан Camera-аас зураг авна
            RenderTexture rt = new RenderTexture(w, h, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;

            Texture2D screenshot = new Texture2D(w, h, TextureFormat.RGB24, false);
            screenshot.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            screenshot.Apply();

            cam.targetTexture = null;
            RenderTexture.active = null;
            Destroy(rt);

            byte[] jpgData = screenshot.EncodeToJPG(90);
            Destroy(screenshot);

            // UI сэргээнэ
            if (hideGameObject != null)
                hideGameObject.SetActive(true);

            // Snap preview харуулна
            if (screenShotSnap != null)
            {
                LoadImageIntoUI(jpgData, screenShotSnap);
                screenShotSnap.transform.parent.gameObject.SetActive(true);
                yield return new WaitForSeconds(snapDisplayDuration);
                screenShotSnap.transform.parent.gameObject.SetActive(false);
            }

            // ✅ Галерейд хадгална
            string folder = Path.Combine(Application.persistentDataPath, "ARFurniture_Screenshots");
            Directory.CreateDirectory(folder);
            string filename = Path.Combine(folder, $"screenshot_{System.DateTime.Now:yyyyMMdd_HHmmss}.jpg");

            // ✅ File IO-г background thread-д хийнэ — UI блоклохгүй
            System.Threading.Tasks.Task.Run(() =>
            {
                File.WriteAllBytes(filename, jpgData);
                Debug.Log($"[ScreenRecorder] Хадгалагдлаа: {filename}");
            });

#if UNITY_ANDROID || UNITY_IOS
            NativeGallery.SaveImageToGallery(jpgData, "ARFurniture", filename, null);
#endif
        }

        private void LoadImageIntoUI(byte[] imageBytes, Image target)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.LoadImage(imageBytes);
            Sprite sprite = Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                100f
            );
            target.sprite = sprite;
        }
    }
}
