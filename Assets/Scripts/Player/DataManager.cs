using System.Collections.Generic; 
using UnityEngine;

public class DataManager : MonoBehaviour
{

    public static DataManager Instance { get; private set; }

    [Header("씬이 이동해도 저장될 스킬 데이터")]
  
    public List<string> savedSkills = new List<string>();

    void Awake()
    {
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

       
        DontDestroyOnLoad(gameObject);
    }
}