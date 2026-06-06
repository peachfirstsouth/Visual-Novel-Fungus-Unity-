using TMPro;
using UnityEngine;

public class LocalizeObject : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textComponent;
    string originalText;

    private void Start()
    {
        originalText = textComponent.text;
    }

    public void UpdateText(int lan = -1)
    {
        if(lan == -1)
        {
            return;
        }
        textComponent.text = originalText.Split('/')[lan];
    }
}
