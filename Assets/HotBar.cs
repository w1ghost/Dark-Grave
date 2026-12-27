using UnityEngine;
using UnityEngine.UI;

public class HotBar : MonoBehaviour
{
    public Image[] itemIcons;
    public string[] items = new string[4];
    public GameObject[] slotHighlights;
    private int selectedIndex = 0;
    public PlayerController player; // посилання на скрипт PlayerController

    void Start()
    {
        UpdateHighLight();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            selectedIndex = 0;
            UpdateHighLight();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            selectedIndex = 1;
            UpdateHighLight();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            selectedIndex = 2;
            UpdateHighLight();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            selectedIndex = 3;
            UpdateHighLight();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (items[selectedIndex] == "Apple")
            {
                player.Heal(20);
                items[selectedIndex] = "";
                itemIcons[selectedIndex].enabled = false;
            }
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (items[selectedIndex] == "Meet")
            {
                player.Heal(35);
                items[selectedIndex] = "";
                itemIcons[selectedIndex].enabled = false;
            }
        }
    }

    public bool AddItem(string itemName, Sprite icon) // Додає предмет до першого порожнього слота
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (string.IsNullOrEmpty(items[i]))
            {
                items[i] = itemName;
                itemIcons[i].sprite = icon;
                itemIcons[i].enabled = true;
                return true;
            }
        }
        return false;
    }

    void UpdateHighLight()
    {
        for (int i = 0; i < slotHighlights.Length; i++)
        {
            slotHighlights[i].SetActive(i == selectedIndex);
        }
    }
}
