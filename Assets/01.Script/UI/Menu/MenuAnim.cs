using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuAnim : MonoBehaviour
{
    [SerializeField] float cameraMoveAmount = 10f;
    Vector3 defaultCameraPos;
    Transform cameraTr;

    [Space(15f)]
    [SerializeField] float lightMoveAmount = 10f;
    Vector3 defaultLightRot;
    [SerializeField] Transform lightTr;

    [Space(15f)]
    [SerializeField] float animSpeed = 0.5f;
    float _time = 0f;

    // Start is called before the first frame update
    void Start()
    {
        cameraTr = Camera.main.transform;
        defaultCameraPos = cameraTr.position;

        defaultLightRot = lightTr.rotation.eulerAngles;

        _time = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        _time += Time.deltaTime;

        Vector3 cameraPos = defaultCameraPos;
        cameraPos.y += Mathf.Sin(_time * animSpeed) * cameraMoveAmount;

        Vector3 lightRot = defaultLightRot;
        lightRot.y += Mathf.Sin(_time * animSpeed + 0.5f) * lightMoveAmount;

        cameraTr.position = cameraPos;
        lightTr.rotation = Quaternion.Euler(lightRot);
    }
}
