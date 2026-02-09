using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {get; private set;}
    public bool isNext {get; set;}
    [SerializeField] private GameObject[] Dropers;
    [SerializeField] private Transform SeedPosition;
    // Start is called before the first frame update
    void Start()
    {
        Instance=this;
        isNext=false;
        CreateDroper();
    }

    // Update is called once per frame
    void Update()
    {
        if(isNext){
            isNext=false;
            Invoke("CreateDroper",1f);
        }

        if(Input.GetKey(KeyCode.Escape)){
            SceneManager.LoadScene(0);
        }
    }

    private void CreateDroper(){
        int i=Random.Range(0,Dropers.Length-1);
        Instantiate(Dropers[i],SeedPosition.position,Quaternion.identity);
    }
    
}
