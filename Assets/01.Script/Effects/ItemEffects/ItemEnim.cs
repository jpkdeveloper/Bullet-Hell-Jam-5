using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class ItemEnim : MonoBehaviour
{
    [SerializeField] float upDownMoveAmount = 0.15f;
    Vector3 defaultPos;

    [Space(10f)]
    [SerializeField] float rotateSpeed = 90f;

    float _time;

    // Start is called before the first frame update
    void Start()
    {
        defaultPos = transform.localPosition;

        _time = 0;
    }

    // Update is called once per frame
    void Update()
    {
        transform.localPosition = defaultPos + Vector3.up * Mathf.Sin(_time * rotateSpeed * Mathf.Deg2Rad) * upDownMoveAmount;

        transform.rotation = Quaternion.Euler(0f, _time * rotateSpeed, 0f);

        _time += Time.deltaTime;
    }
}
