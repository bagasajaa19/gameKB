using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour {
    public PlayerHealth playerHealth;
    public Slider healthSlider;

    void Start() {
        healthSlider.maxValue = playerHealth.health;
        healthSlider.value = playerHealth.health;
    }

    void Update() {
        healthSlider.value = playerHealth.health;
    }
}
