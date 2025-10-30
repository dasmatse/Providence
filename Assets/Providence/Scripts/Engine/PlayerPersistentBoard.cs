using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PersistentCardData
{
    public string cardId;
    public int slotIndex;
}

public static class PlayerPersistentBoard // класс для сохранения и загрузки persistent карт
{
    private const string SAVE_KEY = "PersistentCards";

    public static void Save(List<PersistentCardData> cards) // сохранение persistent карт
    {
        string json = JsonUtility.ToJson(new CardListWrapper { cards = cards }); // преобразуем список persistent карт в JSON
        PlayerPrefs.SetString(SAVE_KEY, json);
    }

    public static List<PersistentCardData> Load() // загрузка persistent карт
    {
        if (!PlayerPrefs.HasKey(SAVE_KEY)) return new List<PersistentCardData>();
        var wrapper = JsonUtility.FromJson<CardListWrapper>(PlayerPrefs.GetString(SAVE_KEY)); // преобразуем JSON в список persistent карт  
        return wrapper.cards; // возвращаем список persistent карт
    }

    [System.Serializable]
    private class CardListWrapper // класс для хранения списка persistent карт
    {
        public List<PersistentCardData> cards; // список persistent карт
    }
}
