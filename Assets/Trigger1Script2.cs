using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trigger1Script2 : MonoBehaviour
{
    InstructionsChanger ic;
    // Start is called before the first frame update
    void Start() {
        ic = GameObject.FindGameObjectWithTag("monitor").GetComponent<InstructionsChanger>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other) {
        if (other.tag == "cylinder")
            ic.ones2Correct();
    }

    void OnTriggerExit(Collider other) {
        if (other.tag == "cylinder")
            ic.ones2False();
    }
}
