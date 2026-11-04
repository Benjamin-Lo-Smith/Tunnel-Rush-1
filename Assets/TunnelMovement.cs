//Owen Baumgartner
//10/7/2026

using System.Collections;
using System.Collections.Generic;
using Unity.InferenceEngine.Tokenization;
using Unity.VisualScripting;
using UnityEngine;

public class TunnelMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        double timeMulti = Time.realtimeSinceStartupAsDouble;
        transform.position += new Vector3(0,0,10) * (Time.deltaTime * (float)timeMulti * 0.1f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Destroy"))
        {
            Destroy(gameObject);
        }
    }
}
