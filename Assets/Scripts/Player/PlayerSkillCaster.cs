using System.Collections.Generic;
using UnityEngine;

public class PlayerSkillCaster : MonoBehaviour
{
    [Header("스킬 슬롯 (최대 2개)")]
    public List<string> ownedSkills = new List<string>();

    [HideInInspector] public string currentSkillName = "";
    private int lastUsedSlotIndex = 0;

    [Header("1. 파이어볼 스킬 설정")]
    [SerializeField] private GameObject fireballPrefab;
    [SerializeField] private float fireballSpeed = 12f;
    [SerializeField] private float fireballCooldown = 3f; 
    private float qCooldownTimer = 0f;                   

    [Header("2. 번개 화살 스킬 설정")]
    [SerializeField] private GameObject elecPrefab;
    [SerializeField] private float elecSpeed = 15f;
    [SerializeField] private float elecCooldown = 3f;     
    private float eCooldownTimer = 0f;                     

    void Start()
    {
        if (DataManager.Instance != null)
        {
            ownedSkills = new List<string>(DataManager.Instance.savedSkills);
            if (ownedSkills.Count > 0) currentSkillName = ownedSkills[0];
        }
    }

    void Update()
    {
        
        if (qCooldownTimer > 0) qCooldownTimer -= Time.deltaTime; ;
        if (eCooldownTimer > 0) eCooldownTimer -= Time.deltaTime; ;

       
        if (Input.GetKeyDown(KeyCode.Q) && ownedSkills.Count > 0 && qCooldownTimer <= 0f) 
        {
            ExecuteSkill(ownedSkills[0], true); 
            lastUsedSlotIndex = 0;
        }

     
        if (Input.GetKeyDown(KeyCode.E) && ownedSkills.Count > 1 && eCooldownTimer <= 0f) 
        {
            ExecuteSkill(ownedSkills[1], false); 
            lastUsedSlotIndex = 1;
        }
    }


    private void ExecuteSkill(string skillName, bool isQSlot)
    {
        currentSkillName = skillName;

    
        if (isQSlot) 
        {
            qCooldownTimer = fireballCooldown;
        }
        else
        {
            eCooldownTimer = elecCooldown;   
        }

       
        if (skillName == "Fireball") 
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.FireBallSpawn);
            }
            UseFireballSkill();
        }
        else if (skillName == "Elec") 
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.Boss2Thunder);
            }
            UseElecSkill();
        }
    }

    private void UseFireballSkill()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        float directionX = sr != null && sr.flipX ? -1f : 1f;
        Vector3 spawnPosition = transform.position + new Vector3(directionX * 0.8f, 0f, 0f);
        GameObject fire = Instantiate(fireballPrefab, spawnPosition, Quaternion.identity);
        PlayerFireball fireballScript = fire.GetComponent<PlayerFireball>();
        if (fireballScript != null) fireballScript.Launch(new Vector2(directionX, 0f), fireballSpeed);
    }

    private void UseElecSkill()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

     
        float spawnYHeight = transform.position.y + 3f;

        Vector3 spawnPosition = new Vector3(mouseWorldPos.x, spawnYHeight, 0f);

        GameObject elec = Instantiate(elecPrefab, spawnPosition, Quaternion.identity);
    }

    public string ChangeSkill(string newSkillName)
    {
        if (ownedSkills.Contains(newSkillName)) return "";

        if (ownedSkills.Count < 2)
        {
            ownedSkills.Add(newSkillName);
            currentSkillName = newSkillName;
            SaveToDataManager();
            return "";
        }

        string oldSkill = ownedSkills[lastUsedSlotIndex];
        ownedSkills[lastUsedSlotIndex] = newSkillName;
        currentSkillName = newSkillName;
        SaveToDataManager();

        return oldSkill;
    }

    private void SaveToDataManager()
    {
        if (DataManager.Instance != null)
        {
            DataManager.Instance.savedSkills = new List<string>(ownedSkills);
        }
    }
}