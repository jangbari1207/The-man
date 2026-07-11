using System;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public enum SfxType
    {
        Jump,
        Land,
        Dash,
        Slash,
        BoneHit,
        Hit,
       Move,
       BoneAttack,
       Text,
       ScythAttack,
       ScythHit,
       PumpAttack,
       PumpHit,
       Boss1Attack,
       Boss1Hit,
       Boss1SkillSpawn,
       Boss1SkillBomb,
       OpenChest,
       OpenSFX,
       BatAttack,
       BatHit,
       FireBallSpawn,
       FireBallBomb,
       GolemAttack,
       GolemHit,
       GolemDie,
       WolfAttack,
       WolfHit,
       Boss2Attack,
       Boss2Hit,
       Boss2Die,
       Boss2Walk,
       Boss2SkillSpawn,
       Boss2SkillBomb,
       Boss2Thunder,
       NinjaMove,
       NinjaAttack,
       NinjaHit,
       NinjaTel,
       NinjaDie,
       ScythDie,
       NinjaTel2,
       NinjaDefend,
       FinalAppear,
       FinalSkill1Spawn,
       FinalSkill1Bomb,
       Boss1Die,
       Die,
       FinalSkill2,
       FinalSkill3,
       FinalHit,
       FinalVFX,
       NinjaJump

    }

    public static SoundManager Instance { get; private set; }

    [Serializable]
    public class SfxData
    {
        public SfxType type;
        public AudioClip clip;
    }

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource loopSfxSource;
    [SerializeField] private List<SfxData> sfxList = new List<SfxData>();

    private Dictionary<SfxType, AudioClip> sfxMap = new Dictionary<SfxType, AudioClip>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
        }

        if (loopSfxSource == null)
        {
            loopSfxSource = gameObject.AddComponent<AudioSource>();
            loopSfxSource.playOnAwake = false;
            loopSfxSource.loop = true;
        }

        foreach (SfxData sfx in sfxList)
        {
            if (sfx.clip != null)
            {
                sfxMap[sfx.type] = sfx.clip;
            }
        }
    }

    public void PlaySfx(SfxType type)
    {
        if (sfxMap.TryGetValue(type, out AudioClip clip))
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayLoopSfx(SfxType type)
    {
        if (!sfxMap.TryGetValue(type, out AudioClip clip))
        {
            return;
        }

        if (loopSfxSource.clip == clip && loopSfxSource.isPlaying)
        {
            return;
        }

        loopSfxSource.clip = clip;
        loopSfxSource.loop = true;
        loopSfxSource.Play();
    }

    public void StopLoopSfx()
    {
        if (loopSfxSource == null)
        {
            return;
        }

        loopSfxSource.Stop();
        loopSfxSource.clip = null;
    }
}