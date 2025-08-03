using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class blueSound : MonoBehaviour
{

    public AudioSource blue;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other) {
        blue.Play();
    }
}
