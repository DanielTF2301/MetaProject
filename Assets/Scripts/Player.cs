using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public int health;
    public Slider sliderHealth;
    
    private void Start()
    {
        sliderHealth.value = sliderHealth.maxValue = health;
    }
    
    private void OnCollisionEnter(Collision x)
    {
        Debug.Log("Player" + health);
        if (x.gameObject.CompareTag("Stone"))
        {
            Debug.Log("Player Slider" + sliderHealth.value);
            Destroy(x.gameObject);
            health--;
            sliderHealth.value = health;
        }
    }
}