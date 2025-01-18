using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameTimerTool : MonoBehaviour
{
    private List<ITimer> timers = new List<ITimer>();
    private static GameTimerTool instance;
    public static GameTimerTool Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<GameTimerTool>();
                if (instance == null)
                {
                    GameObject obj = new GameObject("GameTimerTool");
                    instance = obj.AddComponent<GameTimerTool>();
                }
            }
            return instance;
        }
    }
    public void MakeTimer(Func<float> getter,Action<float> setter,float duration)
    {
        Timer<float> timer = new Timer<float>();
        timer.setter = setter;
        timer.targetValue = getter();
        timer.time = duration;
        timers.Add(timer);
    }
    public void MakeTimer<T>(Func<T> getter,Action<T> setter,float duration) where T : struct
    {
        Timer<T> timer = new Timer<T>();
        timer.setter = setter;
        timer.targetValue = getter();
        timer.time = duration;
        timers.Add(timer);
    }

    private void Update() {
        for (int i = 0; i < timers.Count; i++)
        {
            ITimer timer = timers[i];
            timer.currentTime -= Time.deltaTime;
            if (timer.currentTime <= 0)
            {
                timer.DoChange();
            }
        }
        timers.RemoveAll(x=>x.currentTime <= 0);
    }
}

public interface ITimer
{
    float currentTime { get; set; }
    void DoChange();
}
public class Timer<T> : ITimer where T : struct
{
    public float time;
    public T targetValue;
    public Action<T> setter;
    public float currentTime
    {
        get => time; set=> time = value;
    }

    public void DoChange()
    {
        setter(targetValue);
    }
}
