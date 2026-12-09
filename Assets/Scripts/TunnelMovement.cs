//Owen Baumgartner
//10/7/2026

using System.Collections;
using System.Collections.Generic;
using Unity.InferenceEngine.Tokenization;
using Unity.VisualScripting;
using UnityEngine;

public class TunnelMovement : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        //Gets the time spent in the run and increases the game speed based on that value
        double timeMulti = Time.timeSinceLevelLoad;
        transform.position += new Vector3(0,0,10) * (Time.deltaTime * (float)timeMulti * 0.1f);
    }

    //Destroys the tunnel section when it reaches the trigger
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Destroy"))
        {
            Destroy(gameObject);
        }
    }
}
