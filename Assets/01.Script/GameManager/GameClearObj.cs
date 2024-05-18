using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameClearObj : MonoBehaviour
{
    bool isUsed;

    // Start is called before the first frame update
    void Start()
    {
        isUsed = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ClearGame();
        }
    }

    void ClearGame()
    {
        if (isUsed) return;
        isUsed = true;

        GameManager.Instance.ChangeGameState(GameState.CLEAR);
    }
}
