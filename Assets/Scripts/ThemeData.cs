using UnityEngine;

[CreateAssetMenu(fileName = "themeData", menuName = "Data/themeData")]
public class ThemeData: ScriptableObject
{
    public GameObject block;
    public ThemeDataItem[] items = new ThemeDataItem[10];

    public Color bgColor;

    public string nameRu = "Новая тема";
    public string nameEn = "New theme";

    public Object mergeParticle;
    public Object defeatParticle;

    public int maxLevel
    {
        get {
            return this.items.Length - 1;
        }
    }

    public int randomLvlMax
    {
        get
        {
            return this.maxLevel / 2;
        }
    }

    public Sprite spriteForLvl(int lvl) 
    {
        return this.items[lvl].sprite;
    }

    public Color colorForLvl(int lvl) 
    {
        return this.items[lvl].color;
    }
}

[System.Serializable]
public class ThemeDataItem
{
    public Color color;
    public Sprite sprite;
}