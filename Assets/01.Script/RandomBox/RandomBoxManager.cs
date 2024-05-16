using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Events;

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
    [SerializeField] Vector2 controlUIOffset;
    List<RectTransform> controlItemItemUIs = new List<RectTransform>();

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
    }

    private void EndRandomBox()
    {
        Time.timeScale = 1f;//Turn on Time

        //Turn off UI;
        randomBoxUI.SetActive(false);

        //Remove all Listeners
        OnAcceptRandomBox.RemoveAllListeners();
        OnRefuseRandomBox.RemoveAllListeners();
    }

    #endregion Turn on and off Setting

    #region Control Item Setting
    public void AddControlItem(ControlItem item)
    {
        if (controlItems.Count == maxControlItemNum) return;

        controlItems.Add(item);
    }

    void UpdateContorlItemUI()
    {

    }

    
    #endregion Control Item Setting


    public void ChangeToSuccessPercentage(float value)
    {
        successPercentage = value;
        percentageUI.text = value.ToString() + "%";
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
