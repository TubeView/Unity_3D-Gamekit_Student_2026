using UnityEngine;
using Gamekit3D;
using FMODUnity;
using FMOD.Studio;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioTrigger : MonoBehaviour
{
    public GameObject lightningManager;
    public EventInstance eventInstance;
    public EventReference eventReference;

    public enum TimeOfDay
    {
        Morning,
        Day,
        Evening,
        Night
    }

    public TimeOfDay timeOfDay;

    private float time;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        eventInstance = RuntimeManager.CreateInstance(eventReference);
        eventInstance.start();
        //time = lightningManager.LightningManager.CurrentTime;
    }

    // Update is called once per frame
    void Update()
    {
        //time = lightningManager.LightningManager.CurrentTime;
        //eventInstance.stop(STOP_MODE.ALLOWFADEOUT);
        switch (timeOfDay)
        {
            case TimeOfDay.Morning:
                eventInstance.setParameterByNameWithLabel("TimeOfDay","Morning");
                Debug.Log("Time of day is now morning");
                break;
            case TimeOfDay.Day:
                eventInstance.setParameterByNameWithLabel("TimeOfDay","Day");
                Debug.Log("Time of day is now day");
                break;
            case TimeOfDay.Evening:
                eventInstance.setParameterByNameWithLabel("TimeOfDay","Evening");
                Debug.Log("Time of day is now evening");
                break;
            case TimeOfDay.Night:
                eventInstance.setParameterByNameWithLabel("TimeOfDay","Night");
                Debug.Log("Time of day is now night");
                break;
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        eventInstance.setParameterByName("Progression",1);
    }
    public void OnTriggerExit(Collider other)
    {
        eventInstance.setParameterByName("Progression",0);
    }
    
}