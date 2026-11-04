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
    public GameObject[] TunnelSections;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("NewWallTrigger"))
        {
            int index = Random.Range(0, TunnelSections.Length);
            int randRot = Random.Range(0, 360);
            Instantiate(TunnelSections[index], new Vector3(0, 0, -22), Quaternion.identity);

        }
    }
}
