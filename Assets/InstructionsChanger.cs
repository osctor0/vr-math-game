using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InstructionsChanger : MonoBehaviour
{

    public TMPro.TMP_Text Instructions;
    public TMPro.TMP_Text Timer;
    public float time;

    private bool blueFound = false;
    private bool redFound = false;
    private bool greenFound = false;

    private bool hundreds1 = false;
    private bool tens1 = false;
    private bool ones1 = false;
    private bool firstDone = false;
    private bool hundreds2 = false;
    private bool tens2 = false;
    private bool ones2 = false;
    private bool hundreds3 = false;
    private bool tens3 = false;
    private bool ones3 = false;
    private bool updateTimer = false;
    private bool hasBeenTriggerdd = false;
    // Start is called before the first frame update
    void Start() {
        time = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (blueFound == true && greenFound == true && redFound == true)
            allItemsFound();
            //hasBeenTriggerd = true;
            
            

        if (hundreds1 == true && tens1 == true && ones1 == true) 
            ifCorrect1();
        
        if (hundreds2 == true && tens2 == true && ones2 == true && firstDone == true)
            ifCorrect2();
        if (updateTimer == true)
            time += Time.deltaTime;
            Timer.text = time.ToString();
        
    }

    public void blueFoundCorrect(){
        blueFound = true;
    }

    public void redFoundCorrect(){
        redFound = true;
    }
    
    public void greenFoundCorrect(){
        greenFound = true;
    }

    public void blueRemoved(){
        blueFound = false;
    }

    public void redRemoved(){
        redFound = false;
    }
    
    public void greenRemoved(){
        greenFound = false;
    }


    public void hundreds1Correct() {
        hundreds1 = true;
    }
    
    public void hundreds1False() {
        hundreds1 = false;
    }

    public void tens1Correct() {
        tens1 = true;
    }

    public void tens1False() {
        tens1 = false;
    }

    public void ones1Correct() {
        ones1 = true;
    }

    public void ones1False() {
        ones1 = false;
    }


    public void hundreds2Correct() {
        hundreds2 = true;
    }
    
    public void hundreds2False() {
        hundreds2 = false;
    }

    public void tens2Correct() {
        tens2 = true;
    }

    public void tens2False() {
        tens2 = false;
    }

    public void ones2Correct() {
        ones2 = true;
    }

    public void ones2False() {
        ones2 = false;
    }

    public void ifCorrect1() {
        Instructions.text = "What is 96 * 4?";
        firstDone = true;
        //updateTimer = false;
    }

    public void ifCorrect2() {
        //Instructions.text = "NR2 IS CORRECT!";
        updateTimer = false;
        string score = time.ToString();
        Instructions.text = "You did it! Your time is: " + score;
    }

    public void allItemsFound() {
        updateTimer = true;
        Instructions.text = "What is (60 * 5) + 366?";
    }
}
