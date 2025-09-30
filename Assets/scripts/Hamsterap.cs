using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Hamsterap : MonoBehaviour
{   
    int coins = 0;
    int level = 1;
    int coinsForLevelUp = 10;
    int coinsInSec = 2;
    [SerializeField] TextMeshPro coinsText;
    [SerializeField] AudioSource tapAudioSource;
    [SerializeField] TextMeshPro levelText;
    [SerializeField] TextMeshPro coinsForLevelUpText;
    void Start() {
        InvokeRepeating(nameof(IncreaseCoinsInSec), 3, 1);
    }
    void Update() {
        if(Input.GetMouseButtonDown(0)){
            coins++;
            tapAudioSource.Play();
        }
        if(coins >= coinsForLevelUp){
                level++;
                coinsForLevelUp *= 2;
        }
        UpdateUI();
    }
    void UpdateUI(){
        coinsText.text = coins.ToString();
        levelText.text =  $"Уровень:\n{level}";
        coinsForLevelUpText.text = coinsForLevelUp.ToString();
    }
    void IncreaseCoinsInSec(){
        coins += coinsInSec;
    }
    
}
