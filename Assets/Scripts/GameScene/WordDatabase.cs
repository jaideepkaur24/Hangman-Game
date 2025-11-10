using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class CategoryData
{
    public string name;
    public List<string> words;
}

[System.Serializable]
public class WordData
{
    public List<CategoryData> categories;
}

public class WordDatabase : MonoBehaviour
{
    private WordData wordData;

    void Awake()
    {
        LoadWordData();
    }

    void LoadWordData()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("wordData");
        if (jsonFile != null)
        {
            wordData = JsonUtility.FromJson<WordData>(jsonFile.text);
            Debug.Log("Word data loaded successfully!");
        }
        else
        {
            Debug.LogError("Word data JSON not found!");
        }
    }

    public string GetRandomWord(string categoryName)
    {
        if (wordData == null || wordData.categories == null)
        {
            Debug.LogError("Word data not loaded properly!");
            return "ERROR";
        }

        foreach (var category in wordData.categories)
        {
            if (category.name.ToUpper() == categoryName.ToUpper())
            {
                int index = Random.Range(0, category.words.Count);
                return category.words[index];
            }
        }

        Debug.LogWarning("Category not found: " + categoryName);
        return "UNKNOWN";
    }
}
