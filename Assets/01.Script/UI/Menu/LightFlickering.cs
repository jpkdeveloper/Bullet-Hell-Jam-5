using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightFlickering : MonoBehaviour
{
    MeshRenderer meshRenderer;

    float ranValue1;
    float ranValue2;

    // Start is called before the first frame update
    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();

        ranValue1 = Random.Range(0.1f, 1f);
        ranValue2 = Random.Range(0.1f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        //Just Random stuff
        if (Mathf.Sin(ranValue1 * Time.time + ranValue2) + Mathf.Sin(ranValue2 * Time.time + ranValue1) > 0.5f) meshRenderer.enabled = false;
        else meshRenderer.enabled = true;
    }
}
