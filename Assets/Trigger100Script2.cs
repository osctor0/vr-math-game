using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trigger100Script2 : MonoBehaviour
{

    //GameObject trigger100;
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
        if (other.tag == "spikeycube")
            ic.hundreds2Correct();
    }

    void OnTriggerExit(Collider other) {
        if (other.tag == "spikeycube")
            ic.hundreds2False();
    }
}
