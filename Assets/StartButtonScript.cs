using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartButtonScript : MonoBehaviour
{
    InstructionsChanger ic;
    // Start is called before the first frame update
    void Start()
    {
        ic = GameObject.FindGameObjectWithTag("monitor").GetComponent<InstructionsChanger>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other) {
        if (other.tag == "spikeycube")
            ic.blueFoundCorrect();

        if (other.tag == "box")
            ic.greenFoundCorrect();
        
        if (other.tag == "cylinder")
            ic.redFoundCorrect();
    }

    void OnTriggerExit(Collider other) {
        if (other.tag == "spikeycube")
            ic.blueRemoved();
        
        if (other.tag == "box")
            ic.greenRemoved();
        
        if (other.tag == "cylinder")
            ic.redRemoved();
    }
}
