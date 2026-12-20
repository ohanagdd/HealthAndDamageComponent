using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class PlayerHealth : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth;
    public Slider slider;
    public TMP_Text healthText;

    private void Start()
    {
        healthText.text = "HP: " + currentHealth + " / " + maxHealth;
        slider.maxValue = maxHealth;
        slider.value = currentHealth;
    }

  
    public void ChangeHealth(int amount)
    {
        currentHealth += amount;
        healthText.text = "HP: " + currentHealth + " / " + maxHealth;
        slider.value = currentHealth;


        if (currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}
