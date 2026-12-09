//Owen Baumgartner
//10/7/2026

using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

public class SectionTrigger : MonoBehaviour
{
    //Adds all tunnel sections into an array
    public GameObject[] TunnelSections;

    
    private void OnTriggerEnter(Collider other)
    {
        //Checks if the player runs into the section spawner trigger
        if (other.gameObject.CompareTag("NewWallTrigger"))
        {
            //Chooses a random section and instantiates it
            int index = Random.Range(0, TunnelSections.Length);

            Instantiate(TunnelSections[index], new Vector3(0, 0, -22), Quaternion.identity);


        }
    }
}
