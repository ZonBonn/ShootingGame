using UnityEngine;
using System;
using System.Collections.Generic;

public class TimerGeneric : MonoBehaviour
{

    private List<TimerDataBase> timerDatas = new List<TimerDataBase>();

    // declar custom delegate
    public delegate bool MyCustomDelegate<T>(object sender, T MyCustomEventArgs);

    public void SetTimer<T>(float timer, bool loop, MyCustomDelegate<T> timerAction, T args = null) where T : EventArgs
    {
        TimerData<T> timerData = new TimerData<T>(timer, loop, timerAction, args);
        timerDatas.Add(timerData);
    }

    private void Update()
    {
        for (int idx = timerDatas.Count - 1; idx >= 0; idx--) // khi xóa thì không bỏ xót phần tử
        {
            if (timerDatas[idx].Update(Time.deltaTime, this) == false)
            {
                timerDatas.RemoveAt(idx); // mỗi lần xóa thì nó lại O(n) khá nặng
            }
        }
    }

    private abstract class TimerDataBase
    { // abstract: lớp trìu tượng các lớp con kế thừa bắt buộc phải triển khai các hàm được khai báo ở lớp cha
        public abstract bool Update(float deltaTime, object sender);
    }

    private class TimerData<T> : TimerDataBase where T : EventArgs
    {
        public float timeRemaining;
        public float time;
        public bool loop;
        public MyCustomDelegate<T> callBack;
        public T args;

        public TimerData(float time, bool loop, MyCustomDelegate<T> callBack, T args)
        {
            this.time = time;
            this.timeRemaining = time;
            this.loop = loop;
            this.callBack = callBack;
            this.args = args;
        }

        public override bool Update(float deltaTime, object sender) // xây dựng tiếp hàm của class cha do abstract
        {
            timeRemaining -= deltaTime;

            if (timeRemaining <= 0)
            {
                bool? isShouldContinue = callBack?.Invoke(sender, this.args);

                if (loop)
                {
                    timeRemaining = time;
                    return true;
                }
                else
                {
                    if (isShouldContinue == true)
                    {
                        timeRemaining = time;
                        return true;
                    }
                    else
                        return false;
                }
            }
            return true;
        }
    }

    public void clearTimerDatas()
    {
        timerDatas.Clear();
    }
}

// Others EventArgs Custom (viết ở đây (publishers) hay ở subcribers cũng được)