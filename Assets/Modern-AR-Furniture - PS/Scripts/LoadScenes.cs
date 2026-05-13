using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjektSumperk
{
    public class LoadScenes : MonoBehaviour
    {
        public void LoadScene(int i)
        {
            SceneManager.LoadScene(i);
        }
    }
}
