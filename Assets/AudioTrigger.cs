using UnityEngine;
using Gamekit3D;
using FMODUnity;
using FMOD.Studio;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioTrigger : MonoBehaviour
{

    //public EventInstance eventInstance;
    //public EventReference eventReference;
    private int enters;

    
    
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
        /*eventInstance = RuntimeManager.CreateInstance(eventReference);
        eventInstance.start();*/
        //enters = 0;
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("Enters: " + enters);
        /*if (enters >= 2)
        {
            eventInstance.stop(STOP_MODE.ALLOWFADEOUT);
        }*/
    }

    public void OnTriggerEnter(Collider other)
    {
        switch (collisionEnterAction)
        {
            case Action.Start:
                //AudioManager.PlayMusic(eventInstance);
                break;
            case Action.Stop:
                //eventInstance.stop(STOP_MODE.ALLOWFADEOUT);
                break;
            case Action.Progress:
                //eventInstance.setParameterByName("Progression", 1);
                break;
            case Action.Deprogress:
                //eventInstance.setParameterByName("Progression", 0);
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
                //AudioManager.PlayMusic(eventInstance);
                break;
            case Action.Stop:
                //eventInstance.stop(STOP_MODE.ALLOWFADEOUT);
                break;
            case Action.Progress:
                //eventInstance.setParameterByName("Progression", 1);
                break;
            case Action.Deprogress:
                //eventInstance.setParameterByName("Progression", 0);
                break;
        }
    }
    
}