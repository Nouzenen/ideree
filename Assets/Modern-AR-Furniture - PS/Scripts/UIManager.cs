using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace ProjektSumperk
{
    public class UIManager : MonoBehaviour
    {
        public void SceneLoad(int i)
        {
            SceneManager.LoadScene(i);
        }
    }
}
