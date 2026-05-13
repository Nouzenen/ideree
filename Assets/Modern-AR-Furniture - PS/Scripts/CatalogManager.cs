using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ProjektSumperk
{
    [System.Serializable]
    public class Popular
    {
        public Sprite image;
        public string description;
    }

    [System.Serializable]
    public class Chair
    {
        public Sprite image;
        public string description;
    }

    [System.Serializable]
    public class Desk
    {
        public Sprite image;
        public string description;
    }

    [System.Serializable]
    public class Sofa
    {
        public Sprite image;
        public string description;
    }

    [System.Serializable]
    public class Bed
    {
        public Sprite image;
        public string description;
    }

    public class CatalogManager : MonoBehaviour
    {
        public Popular[] populars;
        public Chair[] chairs;
        public Desk[] desks;
        public Sofa[] sofas;
        public Bed[] beds;
        public GameObject prefab;
        public Transform parerntPopular, parerntChair, parerntDesk, parerntSofa, parerntBed, parerntFav;
        public GameObject detailsPanel;

        private void Start()
        {
            InstantiatePopular();
        }

        public void InstantiatePopular()
        {
            AssignData.index = 0;
            if (parerntPopular.childCount > 0)
                return;
    
            foreach (Popular popular in populars)
            {
                GameObject item = Instantiate(prefab);
                item.transform.SetParent(parerntPopular, false);
                item.transform.GetChild(0).GetComponent<Image>().sprite = popular.image;
                item.transform.GetChild(1).GetComponent<TMP_Text>().text = popular.image.name;
                item.transform.GetChild(2).GetComponent<TMP_Text>().text = "$199";
                item.transform.GetChild(4).GetComponent<TMP_Text>().text = popular.description;
            }
        }

        public void InstantiateChairs()
        {
            AssignData.index = 1;
            if (parerntChair.childCount > 0)
                return;


            foreach (Chair chair in chairs)
            {
                GameObject item = Instantiate(prefab);
                item.transform.SetParent(parerntChair, false);
                item.transform.GetChild(0).GetComponent<Image>().sprite = chair.image;
                item.transform.GetChild(1).GetComponent<TMP_Text>().text = chair.image.name;
                item.transform.GetChild(2).GetComponent<TMP_Text>().text = "$299";
                item.transform.GetChild(4).GetComponent<TMP_Text>().text = chair.description;
            }
        }

        public void InstantiateDesk()
        {
            AssignData.index = 2;
            if (parerntDesk.childCount > 0)
                return;


            foreach (Desk desk in desks)
            {
                GameObject item = Instantiate(prefab);
                item.transform.SetParent(parerntDesk, false);
                item.transform.GetChild(0).GetComponent<Image>().sprite = desk.image;
                item.transform.GetChild(1).GetComponent<TMP_Text>().text = desk.image.name;
                item.transform.GetChild(2).GetComponent<TMP_Text>().text = "$399";
                item.transform.GetChild(4).GetComponent<TMP_Text>().text = desk.description;
            }
        }

        public void InstantiateSofa()
        {
            AssignData.index = 3;
            if (parerntSofa.childCount > 0)
                return;


            foreach (Sofa sofa in sofas)
            {
                GameObject item = Instantiate(prefab);
                item.transform.SetParent(parerntSofa, false);
                item.transform.GetChild(0).GetComponent<Image>().sprite = sofa.image;
                item.transform.GetChild(1).GetComponent<TMP_Text>().text = sofa.image.name;
                item.transform.GetChild(2).GetComponent<TMP_Text>().text = "$599";
                item.transform.GetChild(4).GetComponent<TMP_Text>().text = sofa.description;
            }
        }

        public void InstantiateBed()
        {
            AssignData.index = 4;
            if (parerntBed.childCount > 0)
                return;


            foreach (Bed bed in beds)
            {
                GameObject item = Instantiate(prefab);
                item.transform.SetParent(parerntBed, false);
                item.transform.GetChild(0).GetComponent<Image>().sprite = bed.image;
                item.transform.GetChild(1).GetComponent<TMP_Text>().text = bed.image.name;
                item.transform.GetChild(2).GetComponent<TMP_Text>().text = "$799";
                item.transform.GetChild(4).GetComponent<TMP_Text>().text = bed.description;
            }
        }

        public void InstantiateFavourite()
        {
            AssignData.index = 0;
            if (parerntFav.childCount > 0)
                return;

            foreach (Popular popular in populars)
            {
                GameObject item = Instantiate(prefab);
                item.transform.SetParent(parerntFav, false);
                item.transform.GetChild(0).GetComponent<Image>().sprite = popular.image;
                item.transform.GetChild(1).GetComponent<TMP_Text>().text = popular.image.name;
                item.transform.GetChild(2).GetComponent<TMP_Text>().text = "$450";
                item.transform.GetChild(4).GetComponent<TMP_Text>().text = popular.description;
            }
        }
    }
}
