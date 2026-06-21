using UnityEngine;
using System;
// 개임 전체 흐름을 관리하는 스크립트

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // 전체 게임 진행 시간
    public float gameTime = 30f;
    // 현재 남은 시간
    private float currentTime;

    // 게임 종료 여부 확인 변수
    public bool isGameOver = false;

    // ResultUI 참조
    public ResultUI resultUI;
    // GameUI 참조
    public GameUI gameUI;

    private int score = 0;

    // 해당 유니티 파일 내에서 이 스크립트는 단 한개만 존재할 수 있음
    void Awake()
    {
        Instance = this;
    }

    // 게임 시작 시 한 번 실행
    void Start()
    {
        // 현재 시간을 전체 시간으로 초기화
        currentTime = gameTime;
    }

    // 매 프레임마다 실행
    void Update()
    {
        // 게임이 끝났으면 실행하지 않음
        if (isGameOver) return;

        // 시간 감소
        currentTime -= Time.deltaTime;

        // UI에 남은 시간 전달
        gameUI.UpdateTime(currentTime);

        // 시간이 0 이하가 되면 게임 종료
        if (currentTime <= 0)
        {
            EndGame();
        }
    }

    // 게임 종료 처리 함수
    void EndGame()
    {
        // 게임 종료 상태로 변경
        isGameOver = true;

        // GameUI 숨기기
        gameUI.Hide();
        // ResutlUI 화면에 띄우기
        resultUI.Show(score);
    }

    // 수정이 클릭될 때마다 호출되어 점수를 올리고 UI를 갱신
    public void UpdateScore()
    {
        score++;
        gameUI.UpdateScore(score);
    }
}