using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IRandomBoxContent
{
    public float DefaultPercentage { get;}

    public string DescribeUI { get; }

    public void OnRandomBoxAccept(bool isUpgrade);

    public void OnRandomBoxRefuse();

}

public class RandomBoxContent : MonoBehaviour, IRandomBoxContent
{
    [SerializeField, Range(0f, 100f)] float defaultPercentage = 50f;
    public float DefaultPercentage => defaultPercentage;

    [SerializeField] string describeUI;
    public string DescribeUI => describeUI;

    bool isUsed = false;

    void Start()
    {
        Init();
    }

    private void OnTriggerEnter(Collider other)
    {
        //When content object contect Player the Random Box System starts
        if (other.gameObject.CompareTag("Player")) StartRandomBox();
    }

    protected virtual void Init()
    {
        isUsed = false;
    }

    void StartRandomBox()
    {
        if (isUsed) return;
        isUsed = true;

        RandomBoxManager.Instance.StartRandomBox(this);
    }

    void DestroyContent()
    {
        Destroy(gameObject);
    }

    #region Accept and Refuse Setting
    public virtual void OnRandomBoxAccept(bool isUpgrade)
    {
        DestroyContent();
    }

    public virtual void OnRandomBoxRefuse()
    {
        DestroyContent();
    }
    #endregion Accept and Refuse Setting
}
