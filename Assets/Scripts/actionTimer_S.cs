using UnityEngine;
using System;
using System.Collections.Generic;

public class actionTimer_S : MonoBehaviour
{

    private List<TimerData> timerDatas = new List<TimerData>();
    
    // public event EventHandler<MyEventArgs> MyEvent;
    public MyEventArgs myEventArgs = new MyEventArgs();

    public void SetTimer(float timer, bool loop, EventHandler<MyEventArgs> timerAction)
    {
        TimerData timerData = new TimerData(timer, loop, timerAction);
        timerDatas.Add(timerData);
    }

    private void Update()
    {
        for (int idx = timerDatas.Count - 1; idx >= 0; idx--) // khi xóa thì không bỏ xót phần tử
        {
            TimerData tmpTimerData = timerDatas[idx];
            tmpTimerData.timeRemaining -= Time.deltaTime;
            if (tmpTimerData.timeRemaining <= 0f)
            {
                tmpTimerData.callBack.Invoke(this, myEventArgs);
                if (tmpTimerData.loop == true)
                {
                    tmpTimerData.timeRemaining = tmpTimerData.time;
                }
                else
                {
                    if (myEventArgs.CountMySprite - 1 <= myEventArgs.currentIdx)
                    {
                        timerDatas.RemoveAt(idx);
                    }
                    else
                        tmpTimerData.timeRemaining = tmpTimerData.time;
                }
            }
        }
    }

    private class TimerData
    {
        public float timeRemaining;
        public float time;
        public bool loop;
        public EventHandler<MyEventArgs> callBack;

        public TimerData(float time, bool loop, EventHandler<MyEventArgs> callBack)
        {
            this.time = time;
            this.timeRemaining = time;
            this.loop = loop;
            this.callBack = callBack;
        }
    }

    public void clearTimerDatas()
    {
        timerDatas.Clear();
    }

    
}
public class MyEventArgs : EventArgs
{
    public int CountMySprite;
    public int currentIdx;

}