using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ProjektSumperk
{
    // ✅ Нэг ерөнхий класс болгосон — Popular, Chair, Desk, Sofa, Bed тусдаа байсныг нэгтгэв
    [System.Serializable]
    public class FurnitureItem
    {
        public Sprite image;
        [TextArea(1, 3)]
        public string description;
        public float price;
    }

    public class CatalogManager : MonoBehaviour
    {
        [Header("Catalog Data")]
        public FurnitureItem[] popularItems;
        public FurnitureItem[] chairItems;
        public FurnitureItem[] deskItems;
        public FurnitureItem[] sofaItems;
        public FurnitureItem[] bedItems;

        [Header("UI References")]
        public GameObject itemPrefab;

        // ✅ Typo засав: parernt → parent
        public Transform parentPopular;
        public Transform parentChair;
        public Transform parentDesk;
        public Transform parentSofa;
        public Transform parentBed;
        public Transform parentFav;

        public GameObject detailsPanel;

        // ✅ Дуртай зүйлсийн нэрийг хадгалах
        private readonly HashSet<string> favouriteNames = new HashSet<string>();

        private void Start()
        {
            InstantiatePopular();
        }

        // ✅ Нэг ерөнхий арга — давхардсан 6 арга байсныг нэгтгэв
        private void InstantiateCategory(FurnitureItem[] items, Transform parent, int categoryIndex)
        {
            AssignData.index = categoryIndex;

            if (parent.childCount > 0)
                return;

            foreach (FurnitureItem item in items)
            {
                GameObject go = Instantiate(itemPrefab);
                go.transform.SetParent(parent, false);
                go.transform.GetChild(0).GetComponent<Image>().sprite = item.image;
                go.transform.GetChild(1).GetComponent<TMP_Text>().text = item.image.name;
                go.transform.GetChild(2).GetComponent<TMP_Text>().text = $"${item.price:F0}";
                go.transform.GetChild(4).GetComponent<TMP_Text>().text = item.description;
            }
        }

        public void InstantiatePopular()  => InstantiateCategory(popularItems, parentPopular, 0);
        public void InstantiateChairs()   => InstantiateCategory(chairItems,   parentChair,   1);
        public void InstantiateDesks()    => InstantiateCategory(deskItems,    parentDesk,    2);
        public void InstantiateSofas()    => InstantiateCategory(sofaItems,    parentSofa,    3);
        public void InstantiateBeds()     => InstantiateCategory(bedItems,     parentBed,     4);

        // ✅ Дуртай зүйлс нь жинхэнэ favourite жагсаалтаас авна
        public void InstantiateFavourite()
        {
            AssignData.index = 0;

            if (parentFav.childCount > 0)
                return;

            var favItems = GetFavouriteItems();
            if (favItems.Count == 0)
            {
                Debug.Log("[CatalogManager] Дуртай зүйл байхгүй байна.");
                return;
            }

            foreach (FurnitureItem item in favItems)
            {
                GameObject go = Instantiate(itemPrefab);
                go.transform.SetParent(parentFav, false);
                go.transform.GetChild(0).GetComponent<Image>().sprite = item.image;
                go.transform.GetChild(1).GetComponent<TMP_Text>().text = item.image.name;
                go.transform.GetChild(2).GetComponent<TMP_Text>().text = $"${item.price:F0}";
                go.transform.GetChild(4).GetComponent<TMP_Text>().text = item.description;
            }
        }

        public void AddToFavourite(string itemName)
        {
            favouriteNames.Add(itemName);
            // Favourite панелийг дахин үүсгэхийн тулд хуучин children-ийг устгана
            foreach (Transform child in parentFav)
                Destroy(child.gameObject);
        }

        private List<FurnitureItem> GetFavouriteItems()
        {
            var all = new List<FurnitureItem>();
            all.AddRange(popularItems);
            all.AddRange(chairItems);
            all.AddRange(deskItems);
            all.AddRange(sofaItems);
            all.AddRange(bedItems);
            return all.FindAll(item => favouriteNames.Contains(item.image.name));
        }
    }
}
