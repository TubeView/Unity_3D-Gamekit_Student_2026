using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using System.Collections;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    
    //public float combatTimer;
    private bool inCombat = false;
    public EventReference combatReference;
    public EventInstance combatInstance;
    
    private Coroutine combatCoroutine;
    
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
        combatInstance = RuntimeManager.CreateInstance(combatReference);
    }

    // Update is called once per frame
    void Update()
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
    
    private IEnumerator CombatCoroutine()
    {
        yield return new WaitForSeconds(3f);
        combatInstance.stop(STOP_MODE.ALLOWFADEOUT);
        inCombat = false;
    }
    
    public void PlaySound(string soundName)
    {
        Debug.Log(soundName);
    }

    
}
