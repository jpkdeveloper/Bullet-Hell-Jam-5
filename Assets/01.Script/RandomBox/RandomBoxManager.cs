using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Events;
using UnityEngine.UI;

public class RandomBoxManager : MonoBehaviour
{
    //Using with singleton
    private static RandomBoxManager instance;
    public static RandomBoxManager Instance { get => instance; }

    [SerializeField] GameObject randomBoxUI;

    [SerializeField] TMP_Text percentageUI;
    float successPercentage;
    public float SuccessPercentage { get => successPercentage; }

    [SerializeField] TMP_Text describeUI;

    [Space(10f)]
    [SerializeField] GameObject acceptUI;
    [SerializeField] TMP_Text afterEndDescriveUI;

    [Header("Control Item Setting")]
    [SerializeField] int maxControlItemNum = 4;
    List<ControlItem> controlItems = new List<ControlItem>();

    [SerializeField] RectTransform controlItemUIPrefab;
    [SerializeField] RectTransform controlUIOffset;
    List<RectTransform> controlItemUIs = new List<RectTransform>();

    [Space(10f)]
    [SerializeField] RectTransform itemButtonPrefab;
    [SerializeField] RectTransform itemButtonOffset;
    List<RectTransform> itemButtons = new List<RectTransform>();

    [Header("Effect Settings")]
    [SerializeField] Gradient percentageUIColorGradient;
    [SerializeField] float percentageUIShakeFPS = 5f;
    [SerializeField] float maxPercentageUIShakePower = 1f;
    [SerializeField] float minPercentageUIShakePower = 0f;
    float currentShakePower;
    Vector2 defaultPercentageUIPos;

    [Space(15f)]
    public UnityEvent<bool> OnAcceptRandomBox;
    public UnityEvent OnRefuseRandomBox;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        randomBoxUI.SetActive(false);
        acceptUI.SetActive(false);

        controlItems = new List<ControlItem>();

        defaultPercentageUIPos = percentageUI.GetComponent<RectTransform>().anchoredPosition;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    #region Accept and Refuse Random box Setting

    void TurnOffAcceptUI()//Just for Testing
    {
        acceptUI.SetActive(false);
    }

    public void Accept()
    {
        //Calculate is Upgrade
        bool isWin = Random.Range(0f, 100f) < successPercentage;

        OnAcceptRandomBox.Invoke(isWin);

        acceptUI.SetActive(true);

        //Doing test Anim
        Invoke("TurnOffAcceptUI", 2f);
        
        EndRandomBox();
    }

    public void Refuse()
    {

        OnRefuseRandomBox.Invoke();

        EndRandomBox();
    }

    #endregion Accept and Refuse Random box Setting

    #region Turn on and off Setting

    public void StartRandomBox(IRandomBoxContent content)
    {
        ChangeEndDescribeUI("");

        Time.timeScale = 0f;//Stop Time

        ChangeToSuccessPercentage(content.DefaultPercentage);

        ChangeDescribeUI(content.DescribeUI);

        //Add Accept and Refuse System on the content
        OnAcceptRandomBox.AddListener(content.OnRandomBoxAccept);
        OnRefuseRandomBox.AddListener(content.OnRandomBoxRefuse);

        //Turn of UI;
        randomBoxUI.SetActive(true);

        //CA Effect
        CAEffectManager.Instance.TurnOnCAEffect();
        CAEffectManager.Instance.PlayCAEffect();

        //Shake Effect
        StartPercentageShake();

        StartControlItemSelectUI(content.ActivateItem);
    }

    private void EndRandomBox()
    {
        CAEffectManager.Instance.TurnOffCAEffectSmooth();

        Time.timeScale = 1f;//Turn on Time

        //Turn off UI;
        randomBoxUI.SetActive(false);

        //Remove all Listeners
        OnAcceptRandomBox.RemoveAllListeners();
        OnRefuseRandomBox.RemoveAllListeners();

        //Turn off Shake effect
        StopPercentageShake();

        FinishSelectItem();
    }

    #endregion Turn on and off Setting

    #region Control Item Setting
    public void AddControlItem(ControlItem item)
    {
        if (controlItems.Count == maxControlItemNum) return;

        controlItems.Add(item);

        UpdateContorlItemUI();
    }

    void UpdateContorlItemUI()
    {
        if(controlItemUIs.Count < controlItems.Count)
        {
            int count = controlItems.Count - controlItemUIs.Count;
            for (int i=0; i< count; i++) {
                controlItemUIs.Add(Instantiate(controlItemUIPrefab,controlItemUIPrefab.transform.parent).GetComponent<RectTransform>());
            }
        }
        Vector2 dir = controlUIOffset.anchoredPosition - controlItemUIPrefab.anchoredPosition;
        for (int i=0; i < controlItems.Count; i++)
        {
            controlItemUIs[i].anchoredPosition = controlItemUIPrefab.anchoredPosition + i * dir;

            Image image = controlItemUIs[i].GetComponent<Image>();

            image.enabled = true;
            image.sprite = controlItems[i].ItemImage;
        }

        for(int i= controlItems.Count;i< controlItemUIs.Count; i++)
        {
            controlItemUIs[i].GetComponent<Image>().enabled = false;
        }
    }

    void StartControlItemSelectUI(bool activeButton = true)
    {
        controlItemUIPrefab.parent.gameObject.SetActive(false);//Turn off the default UI
        if (!activeButton) return;
        itemButtonPrefab.transform.parent.gameObject.SetActive(true);//Turn on the itemButton UI

        if (itemButtons.Count < controlItems.Count)
        {
            int count = controlItems.Count - itemButtons.Count;
            for (int i = 0; i < count; i++)
            {
                itemButtons.Add(Instantiate(itemButtonPrefab, itemButtonPrefab.transform.parent).GetComponent<RectTransform>());
            }
        }
        //Debug.Log(itemButtons.Count + " and " + controlItems.Count);

        Vector2 dir = itemButtonOffset.anchoredPosition - itemButtonPrefab.anchoredPosition;

        Vector2 startPos = itemButtonPrefab.anchoredPosition - dir * (controlItems.Count - 1) / 2f;

        for(int i=0; i<controlItems.Count; i++)
        {
            itemButtons[i].anchoredPosition = startPos + dir * i;
            itemButtons[i].gameObject.SetActive(true);

            itemButtons[i].gameObject.GetComponent<RandomBoxItemButton>().Init(controlItems[i]);

            //itemButtons[i].gameObject.GetComponent<Image>().sprite = controlItems[i].ItemImage;

            //Button button = itemButtons[i].gameObject.GetComponent<Button>();
            //button.interactable = true;

            //button.onClick.RemoveAllListeners();

            //button.onClick.AddListener(controlItems[i].ActivateItem);
            //button.onClick.AddListener(() => button.interactable = false);
        }
        for(int i= controlItems.Count; i< itemButtons.Count; i++)
        {
            itemButtons[i].gameObject.SetActive(false);
        }
    }
    
    void FinishSelectItem()
    {
        controlItemUIPrefab.parent.gameObject.SetActive(true);//Turn on the default UI
        
        if (itemButtonPrefab.transform.parent.gameObject.activeSelf == false) return;
        itemButtonPrefab.transform.parent.gameObject.SetActive(false);//Turn off the itemButton UI

        for(int i= controlItems.Count - 1; i >= 0; i--)//Remove the used Item
        {
            if (itemButtons[i].GetComponent<Button>().interactable == false)
            {
                controlItems.RemoveAt(i);
            }
        }

        UpdateContorlItemUI();
    }

    #endregion Control Item Setting

    #region Effect Setting

    void StartPercentageShake()
    {
        StopPercentageShake();
        StartCoroutine(ShakePercentage());
    }

    void StopPercentageShake()
    {
        StopCoroutine(ShakePercentage());
    }

    IEnumerator ShakePercentage()
    {
        RectTransform tr = percentageUI.GetComponent<RectTransform>();

        while (true)
        {
            Vector2 dir = Vector2.zero;
            dir.x = Random.Range(-1f, 1f);
            dir.y = Random.Range(-1f, 1f);
            dir.Normalize();

            tr.anchoredPosition = defaultPercentageUIPos + dir * currentShakePower;

            yield return new WaitForSecondsRealtime(1f / percentageUIShakeFPS);
        }
    }

    #endregion Effect Setting


    public void ChangeToSuccessPercentage(float value)
    {
        successPercentage = value;

        percentageUI.color = percentageUIColorGradient.Evaluate(successPercentage / 100f);
        percentageUI.material.SetColor("_OutlineColor", percentageUIColorGradient.Evaluate(successPercentage / 100f));
        percentageUI.text = value.ToString() + "%";

        currentShakePower = Mathf.Lerp(maxPercentageUIShakePower, minPercentageUIShakePower, successPercentage / 100f);
    }

    public void ChangeDescribeUI(string text)
    {
        describeUI.text = text + " :";
    }

    public void ChangeEndDescribeUI(string text)
    {
        afterEndDescriveUI.text = text;
    }
}
