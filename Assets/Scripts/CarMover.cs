using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarMover : MonoBehaviour
{
    [SerializeField] private float carSpeed;
    karakterKontrol karakterKontrol;
    void Start()
    {
        karakterKontrol=FindObjectOfType<karakterKontrol>();
    }

    // Update is called once per frame
    void Update()
    {
        if (karakterKontrol.isAlive)
        {
            transform.Translate(0, 0, carSpeed * Time.deltaTime);
        }
       
    }
}
