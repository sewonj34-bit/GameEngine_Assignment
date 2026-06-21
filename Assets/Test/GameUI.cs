using TMPro;
using UnityEngine;
using System;

// 게임 진행 중 UI를 ㅣ담당하는 스크립트

public class GameUI : MonoBehaviour
{

    // 점수 표시 텍스트
    public TextMeshProUGUI scoreText;
    // 시간 표시 텍스트
    public TextMeshProUGUI timeText;

    // 게임을 시작할 때 ScoreText를 초기화
    void Start()
    {
        UpdateScore(0);
    }

    // 현재 점수를 받아서 UI에 표시하는 함수
    public void UpdateScore(int score)
    {
        // 현재 점수를 계속 갱신하여 출력
        scoreText.text = "Score: " + score;
    }

    // 남은 시간을 받아서 UI에 표시하는 함수
    public void UpdateTime(float time)
    {
        // 소수점을 올림하여 점수 형태로 표시
        timeText.text = "Time: " + Mathf.Ceil(time);
    }

    // GameUI를 숨기는 함수
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}