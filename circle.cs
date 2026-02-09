using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class circle : MonoBehaviour
{
    [SerializeField] private GameObject next;
    public bool used;
    public bool live;
    // Start is called before the first frame update
    void Start()
    {
        used=true;
        live=false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    

    void OnCollisionEnter2D(Collision2D collision){
        this.live=true;
        if(collision.gameObject.CompareTag(this.gameObject.tag) && this.used==true && collision.gameObject.GetComponent<circle>().used==true){
            used=false;
            Vector3 posi1=this.transform.position;
            Vector3 posi2=collision.transform.position;
            Destroy(collision.gameObject);
            Destroy(this.gameObject);
            Instantiate(next,new Vector3 ((posi1.x+posi2.x)/2,(posi1.y+posi2.y)/2,(posi1.z+posi2.z)/2),Quaternion.identity);
            int point=0;
            if(this.gameObject.tag=="circle1"){
                point=2;
            }else if(this.gameObject.tag=="circle2"){
                point=4;
            }else if(this.gameObject.tag=="circle3"){
                point=10;
            }else if(this.gameObject.tag=="circle4"){
                point=20;
            }else if(this.gameObject.tag=="circle5"){
                point=50;
            }else if(this.gameObject.tag=="circle6"){
                point=100;
            }else if(this.gameObject.tag=="circle7"){
                point=200;
            }else if(this.gameObject.tag=="circle8"){
                point=500;
            }
            Score.score_update(point);
        }
    }
}
