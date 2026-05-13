using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace ProjektSumperk
{
    public class AssignData : MonoBehaviour, IPointerClickHandler
    {
        public static int index;
        public void OnPointerClick(PointerEventData eventData)
        {
            FindObjectOfType<CatalogManager>().detailsPanel.SetActive(true);
            //Debug.Log("Button clicked! GameObject: " + eventData.pointerPress.name);
            GameObject.Find("DetailsPanel/ProductImage").GetComponent<Image>().sprite = eventData.pointerPress.transform.GetChild(0).GetComponent<Image>().sprite;
            GameObject.Find("DetailsPanel/Title").GetComponent<TMP_Text>().text = eventData.pointerPress.transform.GetChild(1).GetComponent<TMP_Text>().text;
            GameObject.Find("DetailsPanel/Pricing").GetComponent<TMP_Text>().text = eventData.pointerPress.transform.GetChild(2).GetComponent<TMP_Text>().text;
        }
    }
}
