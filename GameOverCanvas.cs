using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverCanvas : MonoBehaviour
{
    private static Canvas gameovercanvas;
    // Start is called before the first frame update
    void Start()
    {
        gameovercanvas=GetComponent<Canvas>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static void GameOverShow(){
        Time.timeScale=0f;
        gameovercanvas.enabled=true;
    }
}
