using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

[Serializable]
public class HeroStat
{
    public string heroName;
    public int hp;
    public int gold;
}

[Serializable]
public class HeroSave
{
    public int version;
    public List<HeroStat> heroes = new List<HeroStat>();
}

public class GoldKeeper : MonoBehaviour
{
    private int gold;
    private string path;
    private string fileName = "heroes.txt";
    private HeroSave save;

    [ContextMenu("Awake")]
    private void Awake()
    {
        path = Path.Combine(Application.persistentDataPath, fileName);
        save = new HeroSave();
        HeroStat hero = LoadGold();
        hero.heroName = "MÃ©lodie";
        NewHeroTest(hero);
        
        //byte[] nameEncoder = Encoding.UTF8.GetBytes(hero.heroName);
        //Debug.Log(BitConverter.ToString(nameEncoder));

        Debug.Log(string.Join(",", BinaryWriterTest(hero)));
    }

    private byte[] BinaryWriterTest(HeroStat _hero)
    {
        MemoryStream _memory = new MemoryStream();
        using (BinaryWriter _writer = new BinaryWriter(_memory))
        {
            _writer.Write(_hero.heroName);
            _writer.Write(_hero.hp);
            _writer.Flush();
            return _memory.ToArray();
        }
    }
    
    private void NewHeroTest(HeroStat _heroStat)
    {
        if (save != null)
        {
            save.heroes.Add(_heroStat);
        }
        else
        {
            save = new HeroSave();
            save.version = 1;
            save.heroes = new List<HeroStat>();
            HeroStat newHero = NewHeroStat();
            save.heroes.Add(newHero);
        }
        Save();
    }

    private HeroStat NewHeroStat()
    {
        HeroStat newHero = new HeroStat();
        newHero.gold = 100;
        newHero.heroName = "Patrick";
        newHero.hp = 10;
        return newHero;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            NewHeroTest(new HeroStat());
        }
    }

    private HeroStat LoadGold()
    {
        if (!File.Exists(path)) return new HeroStat();
        try
        {
            string _hero = File.ReadAllText(path);
            return new HeroStat();
        }
        catch (Exception e)
        {
            Debug.LogWarning("gold.txt illisible, reset Save : " + e.Message);
            return new HeroStat();
        }
    }

    private void Save()
    {
        string json = JsonUtility.ToJson(save, true);
        File.WriteAllText(path, json);
        Debug.Log(path);
    }
}