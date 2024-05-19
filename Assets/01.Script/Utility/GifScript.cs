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

    float _time = 0f;

    private void Awake()
    {
        material = this.gameObject.GetComponent<Renderer>().material;
    }

    private void Start()
    {
        Restart();
    }

    public void Restart()
    {
        _time = 0f;
        this.gameObject.SetActive(true);
    }

    void Update()
    {
        // get index of frame
        int index = (int)(_time * framesPerSecond) % Frames.Length;
        // check if the Texture array don't equal null
        if (Frames[index] != null)
        {
            // get Renderer of this gameobject
            material.mainTexture = Frames[index];
        }

        _time += Time.deltaTime;

        if(index == Frames.Length - 1) this.gameObject.SetActive(false);
    }

}
