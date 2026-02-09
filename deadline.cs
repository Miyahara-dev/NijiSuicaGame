using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class deadline : MonoBehaviour
{
    [SerializeField] GameObject gameoverpanel;
    // Start is called before the first frame update
    void Start()
    {
        gameoverpanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerStay2D(Collider2D collision){
        if(collision.gameObject.GetComponent<circle>().live==true){
            Time.timeScale=0f;
            gameoverpanel.SetActive(true);
            Debug.Log("die");
        }
    }
}
