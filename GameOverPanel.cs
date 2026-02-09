using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverPanel : MonoBehaviour
{
    private static GameObject gameoverpanel;
    // Start is called before the first frame update
    void Start()
    {
        gameoverpanel=GetComponent<GameObject>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static void GameOverShow(){
        Time.timeScale=0f;
        gameoverpanel.SetActive(true);
    }
}
