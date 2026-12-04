using UnityEngine;

// One character in the shop: a name and its three faces.
[System.Serializable]
public class CharacterSkin
{
    public string characterName;
    public Sprite normal;
    public Sprite flap;
    public Sprite hurt;
}

// A list of all characters, saved as ONE asset file in the project.
// Create it with: Right-click in Project window -> Create -> Flappy Pancake -> Character Database
// Both the shop (MainMenu) and the pancake (GameScene) read from this same file.
[CreateAssetMenu(fileName = "CharacterDatabase", menuName = "Flappy Pancake/Character Database")]
public class CharacterDatabase : ScriptableObject
{
    public CharacterSkin[] characters;

    public int Count
    {
        get { return characters == null ? 0 : characters.Length; }
    }

    public CharacterSkin Get(int index)
    {
        if (Count == 0) return null;
        index = Mathf.Clamp(index, 0, Count - 1);
        return characters[index];
    }
}
