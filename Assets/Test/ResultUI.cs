using TMPro;
using UnityEngine;

// 게임 종료 후 결과 UI를 담당하는 스크립트

public class ResultUI : MonoBehaviour
{
    // 최종 점수 표시 텍스트
    public TextMeshProUGUI finalScoreText;

    // 결과를 화면에 출력하는 함수
    public void Show(int score)
    {
        // ResultUI 활성화
        gameObject.SetActive(true);
        // 전달받은 점수를 화면에 출력
        finalScoreText.text = "Final Score: " + score;
    }
}