using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GifScript : MonoBehaviour
{

    //frames
    [SerializeField]
    Texture[] Frames;

    // speed
    [SerializeField]
    float framesPerSecond = 10f;

    Material material;

    private void Awake()
    {
        material = this.gameObject.GetComponent<Renderer>().material;
    }

    void Update()
    {
        // get index of frame
        int index = (int)(Time.time * framesPerSecond) % Frames.Length;
        // check if the Texture array don't equal null
        if (Frames[index] != null)
        {
            // get Renderer of this gameobject
            material.mainTexture = Frames[index];
        }
    }

}
