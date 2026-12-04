using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public float combatTimer;
    private bool inCombat = false;
    private bool inLowHealth = false;
    private float currentTime;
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
    
    private LightingManager lightningManager;
    
    public enum TimeOfDay
    {
        Morning,
        Day,
        Evening,
        Night
    }
    
    public TimeOfDay timeOfDay;
    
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
        lightningManager = GameObject.Find("TimeOfDay").GetComponent<LightingManager>();
        /*vcaVariable = RuntimeManager.GetVCA("CopyVCAPathFromFMOD");
        vcaDictionary.Add();*/
        combatInstance = RuntimeManager.CreateInstance(combatReference);
        lowHealthInstance = RuntimeManager.CreateInstance(lowHealthReference);
        currentEventInstance = RuntimeManager.CreateInstance(currentEventRef);
        //musicInstance = RuntimeManager.CreateInstance(musicReference);
        
        /*eventInstans.getDescription(out EventDescription eventDescription);
        eventDescription.getPath(out string eventPath);
        Debug.Log(eventPath);
        Debug.Log(eventRef.Path);*/
        //eventDescription.isOneShot(out bool isOS);
    }

    // Update is called once per frame
    void Update()
    {
        currentTime = lightningManager.TimeOfDay;
        Debug.Log((int)currentTime);
        switch ((int)currentTime)
        {
            case 5:
                timeOfDay = TimeOfDay.Morning;
                Debug.Log("It is now morning"); 
                break;
            case 11:
                timeOfDay = TimeOfDay.Day;
                Debug.Log("It is now day"); 
                break;
            case 17:
                timeOfDay = TimeOfDay.Evening;
                Debug.Log("It is now evening"); 
                break;
            case 23:
                timeOfDay = TimeOfDay.Night;
                Debug.Log("It is now night"); 
                break;
        }
    }
    
    public void PlayMusic(EventInstance newEventInstance)
    {
        switch (timeOfDay)
        {
            case TimeOfDay.Morning:
                newEventInstance.setParameterByNameWithLabel("TimeOfDay","Morning");
                break;
            case TimeOfDay.Day:
                newEventInstance.setParameterByNameWithLabel("TimeOfDay","Day");
                break;
            case TimeOfDay.Evening:
                newEventInstance.setParameterByNameWithLabel("TimeOfDay","Evening");
                break;
            case TimeOfDay.Night:
                newEventInstance.setParameterByNameWithLabel("TimeOfDay","Night");
                break;
        }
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
        yield return new WaitForSeconds(combatTimer);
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
