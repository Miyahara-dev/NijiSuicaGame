using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Droper : MonoBehaviour
{
    float speed = 3.0f;
    [SerializeField] private GameObject circle;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 posi=transform.position;
        float rad=this.transform.localScale.x;
        if(Input.GetKey(KeyCode.Space)){
            Instantiate(circle,transform.position,Quaternion.identity);
            Destroy(this.gameObject);
            GameManager.Instance.isNext=true;
        }
        posi.x += Input.GetAxis("Horizontal") * Time.deltaTime * speed;
        posi.x = Mathf.Clamp(posi.x, -4.15f+rad/2, 4.2f-rad/2);
        transform.position=posi;
    }
}
