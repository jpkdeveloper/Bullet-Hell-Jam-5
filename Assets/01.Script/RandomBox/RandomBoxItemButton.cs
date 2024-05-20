using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Weapons;
using static Abilities.AbilitySO;

public class RandomBoxItemButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler//Contorl Item Button System
{
    bool isIn;

    public string itemDescription { get; private set; }

    [SerializeField] TMP_Text itemDescribeUI;

    [Space(10f)]
    [SerializeField] float highlightScale = 1.2f;
    [SerializeField] float animSpeed = 10f;

    Button itemButton;

    Image itemImage;

    RectTransform tr;

    // Start is called before the first frame update
    void Awake()
    {
        //Debug.Log("Start");

        tr = GetComponent<RectTransform>();

        itemButton = GetComponent<Button>();

        itemImage = GetComponent<Image>();

        //itemButton.onClick.AddListener(OnItemButtonClicked);
    }

    // Update is called once per frame
    void Update()
    {
        //if (!itemButton.interactable) this.enabled = false;

        if (isIn)
        {
            tr.localScale = Vector3.Lerp(tr.localScale, Vector3.one * highlightScale, animSpeed * Time.unscaledDeltaTime);
        }
        else
        {
            tr.localScale = Vector3.Lerp(tr.localScale, Vector3.one, animSpeed * Time.unscaledDeltaTime);
        }
    }

    public void Init(ControlItem item)
    {
        this.enabled = true;

        tr.localScale = Vector3.one;

        itemImage.sprite = item.ItemImage;

        itemButton.interactable = true;
        
        itemButton.onClick.RemoveAllListeners();
        itemButton.onClick.AddListener(item.ActivateItem);
        itemButton.onClick.AddListener(OnItemButtonClicked);
        itemButton.onClick.AddListener(CAEffectManager.Instance.PlayCAEffect);

        itemDescription = item.Description;
        itemDescribeUI.text = "";

        isIn = false;
    }

    public void OnItemButtonClicked()
    {
        tr.localScale = Vector3.one;

        itemButton.interactable = false;

        itemDescribeUI.text = "";

        this.enabled = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //Debug.Log("ButtonEnter");
        itemDescribeUI.text = itemDescription;

        isIn = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //Debug.Log("ButtonExit");
        itemDescribeUI.text = "";

        isIn = false;
    }
}
