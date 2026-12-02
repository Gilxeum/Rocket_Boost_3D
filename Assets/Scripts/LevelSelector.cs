using UnityEngine;
using UnityEngine.UI;

public class LevelSelector : MonoBehaviour
{
    
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
            Debug.Log("Unlocked Level: " + unlockedLevel);
            //Getayout group 
            Transform levels = transform.GetChild(1);
            for (int i = 0; i < levels.childCount; i++)
            {
                Transform level = levels.GetChild(i);
                Button button = level.GetComponent<Button>();
                button.interactable = unlockedLevel >= i + 1;
            }
            //Prueba
        }
    

}
