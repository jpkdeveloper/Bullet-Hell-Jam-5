using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Entities;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    Player player;

    [Header("Player Hp Setting")]
    [SerializeField] RectTransform hpUIPrefab;
    [SerializeField] RectTransform hpUIOffset;
    List<Image> hpUIs = new List<Image>();

    [Space(5f)]
    [SerializeField] Color hpColor = Color.white;
    [SerializeField] Color nonHpColor;

    [Header("Level Setting")]
    [SerializeField] TMP_Text levelText;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<Player>();

        player.OnHealthChanged.AddListener(OnPlayerHealtChanged);
        //OnPlayerHealtChanged(player.CurrentHealth);
    }

    private void Update()
    {
        float level = LevelManager.Instance.CurrentLevelNum;
        if (level == 0) levelText.text = string.Empty;
        else levelText.text = "Level " + level;
    }

    void OnPlayerHealtChanged(int hp)
    {
        Vector2 dir = hpUIOffset.anchoredPosition - hpUIPrefab.anchoredPosition;
        for(int i = hpUIs.Count; i < player.MaxHealth; i++)
        {
            RectTransform hpUI = Instantiate(hpUIPrefab,hpUIPrefab.parent);
            hpUI.gameObject.SetActive(true);

            hpUI.anchoredPosition = hpUIPrefab.anchoredPosition + i * dir;
            hpUIs.Add(hpUI.GetComponent<Image>());
        }

        //Debug.Log(player.MaxHealth + " " + hpUIs.Count);

        for(int i=0;i< hp; i++)
        {
            hpUIs[i].color = hpColor;
        }
        for(int i=hp;i < hpUIs.Count; i++)
        {
            hpUIs[i].color = nonHpColor;
        }
    }
}
