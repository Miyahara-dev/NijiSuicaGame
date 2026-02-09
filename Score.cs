using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Score : MonoBehaviour
{
    private static TextMeshProUGUI scoretext;
    private static int score;
    // Start is called before the first frame update
    void Start()
    {
        score=0;
        scoretext=GetComponent<TextMeshProUGUI>();
        scoretext.text="0";
    }

    // Update is called once per frame
    void Update()
    {
        //scoretext.text=score.ToString();
    }

    public static void score_update(int point){
        score+=point;
        scoretext.text=score.ToString();
    }
}
