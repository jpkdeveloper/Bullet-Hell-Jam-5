using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CAEffectManager : StaticInstance<CAEffectManager>
{
    [SerializeField] Material _CAEffectMaterial;

    [Space(10f)]
    [SerializeField] AnimationCurve _CAEffectCurve;
    [SerializeField] float _CAEffectDuration = 0.5f;

    [Space(10f)]
    [SerializeField] AnimationCurve _CASmoothOffCurve;
    [SerializeField] float _CASmoothOffDuration = 0.8f;

    [Space(10f)]
    [SerializeField] AnimationCurve _CASmoothOnCurve;
    [SerializeField] float _CASmoothOnDuration = 0.8f;

    private void Start()
    {
        GameManager.Instance.OnGameOver.AddListener(TurnOnCAEffectSmooth);
        GameManager.Instance.OnGameClear.AddListener(TurnOnCAEffectSmooth);
    }

    private void OnDestroy()
    {
        TurnOffCAEffect();
    }

    #region Effect Setting
    public void TurnOnCAEffect()
    {
        _CAEffectMaterial.SetFloat("_OnValue", 1f);
    }

    public void TurnOffCAEffect()
    {
        _CAEffectMaterial.SetFloat("_OnValue", 0f);
    }

    public void PlayCAEffect()
    {
        StopAllCoroutines();
        //StopCoroutine(CAEffect());
        StartCoroutine(CAEffect());
    }

    public void TurnOffCAEffectSmooth()
    {
        StopAllCoroutines();
        //StopCoroutine(CAEffect());
        //StopCoroutine(CASmoothOnEffect());

        _CAEffectMaterial.SetFloat("_Value", 0f);

        StartCoroutine(CASmoothOffEffect());
    }

    public void TurnOnCAEffectSmooth()
    {
        

        StopAllCoroutines();

        _CAEffectMaterial.SetFloat("_Value", 0.2f);

        StartCoroutine(CASmoothOnEffect());
    }

    IEnumerator CAEffect()
    {
        float _time = 0f;

        while (_time < _CAEffectDuration)
        {
            _CAEffectMaterial.SetFloat("_Value", _CAEffectCurve.Evaluate(_time / _CAEffectDuration));

            _time += Time.unscaledDeltaTime;

            yield return null;
        }

        _CAEffectMaterial.SetFloat("_Value", 0f);
        yield break;
    }

    IEnumerator CASmoothOffEffect()
    {
        float _time = 0f;

        while (_time < _CASmoothOffDuration)
        {
            _CAEffectMaterial.SetFloat("_OnValue", _CASmoothOffCurve.Evaluate(_time / _CASmoothOffDuration));

            _time += Time.unscaledDeltaTime;

            yield return null;
        }

        _CAEffectMaterial.SetFloat("_OnValue", 0f);
        yield break;
    }

    IEnumerator CASmoothOnEffect()
    {
        Debug.Log("In");

        float _time = 0f;

        //WaitForSecondsRealtime wait = new WaitForSecondsRealtime(Time.unscaledDeltaTime);

        while (_time < _CASmoothOnDuration)
        {
            _CAEffectMaterial.SetFloat("_OnValue", _CASmoothOnCurve.Evaluate(_time / _CASmoothOnDuration));

            _time += Time.unscaledDeltaTime;

            Debug.Log("In");

            yield return null;
        }

        _CAEffectMaterial.SetFloat("_OnValue", 1f);
        yield break;
    }

    #endregion Effect Setting
}
