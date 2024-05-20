using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BasicUIButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    bool isIn;

    RectTransform tr;

    [Space(10f)]
    [SerializeField] float highlightScale = 1.2f;
    [SerializeField] float animSpeed = 10f;

    // Start is called before the first frame update
    void Start()
    {
        isIn = false;

        tr = GetComponent<RectTransform>();

        GetComponent<Button>().onClick.AddListener(ButtonReset);
    }

    // Update is called once per frame
    void Update()
    {
        if (isIn)
        {
            tr.localScale = Vector3.Lerp(tr.localScale, Vector3.one * highlightScale, animSpeed * Time.unscaledDeltaTime);
        }
        else
        {
            tr.localScale = Vector3.Lerp(tr.localScale, Vector3.one, animSpeed * Time.unscaledDeltaTime);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //Debug.Log("ButtonEnter");

        isIn = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //Debug.Log("ButtonExit");

        isIn = false;
    }

    void ButtonReset()
    {
        isIn = false;

        tr.localScale = Vector3.one;
    }
}
