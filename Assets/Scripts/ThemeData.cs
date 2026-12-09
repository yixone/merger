using UnityEngine;

[CreateAssetMenu(fileName = "themeData", menuName = "Data/themeData")]
public class ThemeData: ScriptableObject {
    [Header("Blocks theme")]
    public GameObject block;
    public ThemeDataItem[] items = new ThemeDataItem[10];

    [Header("Colors")]
    public Color bgColor;

    [Header("Meta")]
    public string nameRu = "Новая тема";
    public string nameEn = "New theme";

    [Header("Particles")]
    public Object mergeParticle;
    public Object defeatParticle;

    public int maxLevel {
        get { return this.items.Length - 1; }
    }

    public int RandomLvl() {    
        return Random.Range(0, this.maxLevel / 2);   
    }

    public Sprite SpriteForLvl(int lvl) {
        return this.items[lvl].sprite;
    }

    public Color ColorForLvl(int lvl) {
        return this.items[lvl].color;
    }
}

[System.Serializable]
public class ThemeDataItem {
    public Color color;
    public Sprite sprite;
}