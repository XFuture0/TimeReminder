using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuBall : MonoBehaviour
{
    private Button MenuButton;
    private bool Menu_Open = false;
    private void Awake()
    {
        MenuButton = GetComponent<Button>();
        MenuButton.onClick.AddListener(OpenMenu);
    }
    private void OpenMenu()
    {
        if (!GetComponent<ItemDrager>().IsDrag)
        {
            Menu_Open = !Menu_Open;
            transform.GetChild(0).gameObject.SetActive(Menu_Open);
        }
    }
}
