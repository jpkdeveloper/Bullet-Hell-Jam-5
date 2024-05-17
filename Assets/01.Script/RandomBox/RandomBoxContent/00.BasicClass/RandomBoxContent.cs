using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IRandomBoxContent
{
    public float DefaultPercentage { get;}

    public string DescribeUI { get; }

    public bool ActivateItem { get; }

    public void OnRandomBoxAccept(bool isUpgrade);

    public void OnRandomBoxRefuse();

}

public class RandomBoxContent : MonoBehaviour, IRandomBoxContent
{
    [SerializeField, Range(0f, 100f)] float defaultPercentage = 50f;
    public virtual float DefaultPercentage => defaultPercentage;

    [SerializeField, Space(10f)] bool activateItemWhenSelecting = true;
    public bool ActivateItem { get => activateItemWhenSelecting;}

    [SerializeField,Space(10f)] string describeUI;
    public virtual string DescribeUI => describeUI;

    protected bool isUsed = false;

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

    protected virtual void EndContent()
    {
        Destroy(gameObject);
    }

    #region Accept and Refuse Setting
    public virtual void OnRandomBoxAccept(bool isSuccess)
    {
        EndContent();
    }

    public virtual void OnRandomBoxRefuse()
    {
        EndContent();
    }
    #endregion Accept and Refuse Setting
}
