using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    bool[] endings;
    int currentLanguage = -1;
    [SerializeField] TMPro.TMP_Dropdown languageDropdown;

    void Awake()
    {
        endings = new bool[5];
        currentLanguage = PlayerPrefs.GetInt("Language", 1);

        for (int i = 0; i < endings.Length; i++)
        {
            endings[i] = PlayerPrefs.GetInt("Ending" + i, 0) == 1;
        }
    }

    void Start()
    {
        languageDropdown.value = currentLanguage;
        Localize();
    }

    public void SaveEndings()
    {
        for (int i = 0; i < endings.Length; i++)
        {
            PlayerPrefs.SetInt("Ending" + i, endings[i] ? 1 : 0);
        }
        PlayerPrefs.Save();
    }

    public void SetEnding(int index, bool value)
    {
        if (index >= 0 && index < endings.Length)
        {
            endings[index] = value;
        }
    }

    public void SetLanguage(int language)
    {
        currentLanguage = language;
        PlayerPrefs.SetInt("Language", language);
        PlayerPrefs.Save();

        Localize();
    }

    public void Localize()
    {
        foreach (var localizeObject in FindObjectsByType<LocalizeObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            localizeObject.UpdateText(currentLanguage);
        }
    }
}
