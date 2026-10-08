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
    public GameObject TunnelSection;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("NewWallTrigger"))
        {
            Instantiate(TunnelSection, new Vector3(0,0, -10f), Quaternion.identity);
        }
    }
}
