using TMPro;
using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameField;
    
    public string GetUsername()
    {
        return usernameField.text;
    }
}