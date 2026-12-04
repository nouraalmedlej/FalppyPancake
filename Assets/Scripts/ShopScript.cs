using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Attach to "MenuManager" in the MainMenu scene (next to MainMenuScript).
// The shop shows one character at a time with < and > buttons.
public class ShopScript : MonoBehaviour
{
    public CharacterDatabase database;
    public GameObject shopPanel;
    public Image previewImage;          // big picture of the character in the shop
    public TMP_Text nameText;           // character name
    public TMP_Text selectButtonText;   // shows "Select" or "Selected"
    public Image menuCharacterImage;    // optional: a picture on the main menu showing your choice

    private int viewIndex = 0;          // the character currently shown in the shop

    void Start()
    {
        GameSettings.LoadCharacter();
        shopPanel.SetActive(false);
        UpdateMenuImage();
    }

    public void OpenShop()
    {
        viewIndex = GameSettings.characterIndex;
        shopPanel.SetActive(true);
        Refresh();
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
    }

    public void Next()
    {
        viewIndex = (viewIndex + 1) % database.Count;
        Refresh();
    }

    public void Previous()
    {
        viewIndex = (viewIndex - 1 + database.Count) % database.Count;
        Refresh();
    }

    public void SelectCurrent()
    {
        GameSettings.SetCharacter(viewIndex);
        Refresh();
        UpdateMenuImage();
    }

    void Refresh()
    {
        CharacterSkin c = database.Get(viewIndex);
        previewImage.sprite = c.normal;
        nameText.text = c.characterName;
        bool isSelected = viewIndex == GameSettings.characterIndex;
        selectButtonText.text = isSelected ? "Selected" : "Select";
    }

    void UpdateMenuImage()
    {
        if (menuCharacterImage != null && database != null && database.Count > 0)
            menuCharacterImage.sprite = database.Get(GameSettings.characterIndex).normal;
    }
}
