using UnityEngine;
using Gamekit3D;
using FMODUnity;
using FMOD.Studio;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioTrigger : MonoBehaviour
{

    public EventInstance eventInstance;
    public EventReference eventReference;
    /*private LightingManager lightningManager;
    private int enters;
    private float currentTime;

    public enum TimeOfDay
    {
        Morning,
        Day,
        Evening,
        Night
    }

    public TimeOfDay timeOfDay;*/
    
    public enum Action
    {
        Start,
        Stop,
        //Pause,
        //Resume,
        Progress,
        Deprogress
    }

    public Action collisionEnterAction;
    public Action collisionExitAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //AudioManager.instance.PlaySound("ASound");
        //currentTime = lightningManager.CurrentTime;
        eventInstance = RuntimeManager.CreateInstance(eventReference);
        eventInstance.start();
        //enters = 0;
    }

    // Update is called once per frame
    void Update()
    {
        /*Debug.Log("Enters: " + enters);
        /Debug.Log("CurrentTime: " + currentTime);
        /Debug.Log("TimeOfDay: " + timeOfDay);
        /if (enters >= 2)
        {
            eventInstance.stop(STOP_MODE.ALLOWFADEOUT);
        }

        switch (currentTime)
        {
            case 6:
                timeOfDay = TimeOfDay.Morning;
                break;
            case 12:
                timeOfDay = TimeOfDay.Day;
                break;
            case 18:
                timeOfDay = TimeOfDay.Evening;
                break;
            case 24:
                timeOfDay = TimeOfDay.Night;
                break;
        }

        switch (timeOfDay)
        {
            case TimeOfDay.Morning:
                eventInstance.setParameterByNameWithLabel("TimeOfDay","Morning");
                break;
            case TimeOfDay.Day:
                eventInstance.setParameterByNameWithLabel("TimeOfDay","Day");
                break;
            case TimeOfDay.Evening:
                eventInstance.setParameterByNameWithLabel("TimeOfDay","Evening");
                break;
            case TimeOfDay.Night:
                eventInstance.setParameterByNameWithLabel("TimeOfDay","Night");
                break;
        }*/
    }

    public void OnTriggerEnter(Collider other)
    {
        switch (collisionEnterAction)
        {
            case Action.Start:
                eventInstance.start();
                break;
            case Action.Stop:
                eventInstance.stop(STOP_MODE.ALLOWFADEOUT);
                break;
            case Action.Progress:
                eventInstance.setParameterByName("Progression", 1);
                break;
            case Action.Deprogress:
                eventInstance.setParameterByName("Progression", 0);
                break;
        }
        //eventInstance.setParameterByName("Progression",1);
        //enters++;
    }
    public void OnTriggerExit(Collider other)
    {
        switch (collisionExitAction)
        {
            case Action.Start:
                eventInstance.start();
                break;
            case Action.Stop:
                eventInstance.stop(STOP_MODE.ALLOWFADEOUT);
                break;
            case Action.Progress:
                eventInstance.setParameterByName("Progression", 1);
                break;
            case Action.Deprogress:
                eventInstance.setParameterByName("Progression", 0);
                break;
        }
    }
    
}