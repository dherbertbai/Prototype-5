using System;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScript : MonoBehaviour
{
    public void LoadScene(int level)
    {
        SceneManager.LoadScene(level);
        MusicManagerScript.Instance.PlayMusic("Game");
    }
}
