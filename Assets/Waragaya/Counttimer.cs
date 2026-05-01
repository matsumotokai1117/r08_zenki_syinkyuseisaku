using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // UIを使うときに必要

public class Counttimer : MonoBehaviour
{
    [SerializeField]
    Text TimerText;
    float limitTime = 10; // 制限時間

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        limitTime -= Time.deltaTime;

        if (limitTime < 0)
        {
            limitTime = 0;
            Time.timeScale = 0f; // ★ゲーム停止
        }

        TimerText.text = "Time: " + limitTime.ToString("F1");
    }
}