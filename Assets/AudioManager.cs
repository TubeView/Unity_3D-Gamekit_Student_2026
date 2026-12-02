using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    
    //public float combatTimer;
    private bool inCombat = false;
    private bool inLowHealth = false;
    public EventReference combatReference;
    public EventReference lowHealthReference;
    public EventReference musicReference;
    public EventReference currentEventRef;
    public EventInstance combatInstance;
    public EventInstance lowHealthInstance;
    public EventInstance musicInstance;
    public EventInstance currentEventInstance;
    
    private Coroutine combatCoroutine;

    /*private Dictionary<string, VCA> vcaDictionary = new Dictionary<string, VCA>();
    
    private VCA vcaVariable;*/

    public enum Playstate
    {
        Play,
        Stop,
        SetParameter
    }

    public struct MusicEvent
    {
        public string eventName;
        public Playstate[] playstate;
    }
    
    
    
    void Awake()
    {
        if ((instance != null) && (instance != this))
        {
            Destroy(gameObject);
        }
        else if (instance == null || instance != this)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*vcaVariable = RuntimeManager.GetVCA("CopyVCAPathFromFMOD");
        vcaDictionary.Add();*/
        combatInstance = RuntimeManager.CreateInstance(combatReference);
        lowHealthInstance = RuntimeManager.CreateInstance(lowHealthReference);
        currentEventInstance = RuntimeManager.CreateInstance(currentEventRef);
        musicInstance = RuntimeManager.CreateInstance(musicReference);
        
        /*eventInstans.getDescription(out EventDescription eventDescription);
        eventDescription.getPath(out string eventPath);
        Debug.Log(eventPath);
        Debug.Log(eventRef.Path);*/
        //eventDescription.isOneShot(out bool isOS);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void PlayMusic(EventInstance eventInstance, EventInstance newEventInstance)
    {
        
    }

    public void StopMusic(EventInstance eventInstance)
    {
        
    }
    
    public void SetParameter()
    {
        
    }

    public void SpawnJingle()
    {
        
    }
    
    public void Combat()
    {
        if (!inCombat)
        {
            inCombat = true;
            combatInstance.start();
            combatCoroutine = StartCoroutine(CombatCoroutine());
        }
        else
        {
            StopCoroutine(combatCoroutine);
            combatCoroutine = StartCoroutine(CombatCoroutine());
        }
    }
    
    public void Combo()
    {
        
    }

    public void LowHealth()
    {
        if (!inLowHealth)
        {
            inLowHealth = true;
            lowHealthInstance.start();
        }
        else
        {
            lowHealthInstance.stop(STOP_MODE.ALLOWFADEOUT);
        }
    }

    public void GameOver()
    {
        
    }

    public void BossBattle()
    {
        
    }
    
    private IEnumerator CombatCoroutine()
    {
        yield return new WaitForSeconds(3f);
        combatInstance.stop(STOP_MODE.ALLOWFADEOUT);
        inCombat = false;
    }

    /*public void MyVCA()
    {
        if (vcaDictionary.ContainsKey("Master"))
        {
            vcaDictionary["Master"].setVolume(1);
            vcaDictionary["Master"].getVolume(out float volume);
            vcaDictionary.Remove("Master");
        }

    }*/

    
}
