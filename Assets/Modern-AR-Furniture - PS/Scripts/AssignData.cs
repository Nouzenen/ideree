using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace ProjektSumperk
{
    /// <summary>
    /// Бүтээгдэхүүн дээр дарахад дэлгэрэнгүй панелд мэдээллийг дамжуулна.
    /// ✅ GameObject.Find() болон FindObjectOfType() дуудлагыг кэшлэлтээр солив — гүйцэтгэл сайжирна.
    /// </summary>
    public class AssignData : MonoBehaviour, IPointerClickHandler
    {
        public static int index;

        // ✅ Inspector-оос хуваарилна — Find() дуудлага гүйцэтгэлийг удаашруулдаг байсан
        [Header("Detail Panel References")]
        [SerializeField] private GameObject detailsPanel;
        [SerializeField] private Image productImage;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text pricingText;

        private CatalogManager catalogManager;

        private void Awake()
        {
            catalogManager = FindObjectOfType<CatalogManager>();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Transform clickedItem = eventData.pointerPress.transform;

            // ✅ Null шалгалт нэмэв
            if (clickedItem == null) return;

            // Panel нээнэ
            if (detailsPanel != null)
                detailsPanel.SetActive(true);
            else if (catalogManager != null)
                catalogManager.detailsPanel.SetActive(true);

            // Зураг, гарчиг, үнэ дамжуулна
            Image img   = clickedItem.GetChild(0).GetComponent<Image>();
            TMP_Text ttl = clickedItem.GetChild(1).GetComponent<TMP_Text>();
            TMP_Text prc = clickedItem.GetChild(2).GetComponent<TMP_Text>();

            if (productImage != null && img  != null) productImage.sprite = img.sprite;
            if (titleText   != null && ttl  != null) titleText.text       = ttl.text;
            if (pricingText != null && prc  != null) pricingText.text     = prc.text;
        }
    }
}
