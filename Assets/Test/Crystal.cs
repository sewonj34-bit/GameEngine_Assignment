using UnityEngine;

// Crystal 오브젝트를 제어하는 스크립트
// 마우스를 클릭하면 점수가 증가하고 디졸브 효과가 실행되며 오브젝트가 사라짐

public class Crystal : MonoBehaviour
{

    //오브젝트 풀링 시 반환을 위해 가지고 있는 참조값. 크리스탈 스포너에서 할당해줌
    public CrystalSpawner spawner;

    // 디졸브 진행 정도를 저장하는 변수. 2가 되면 사라짐
    private float dissolveAmount = 1f;

    // 수정이 파괴 중인지 확인하는 변수
    private bool isBreaking = false;

    // 각 개체마다 별개의 머터리얼을 사용해야함. 머터리얼을 생성할 Renderer 컴포넌트 선언
    private Renderer rend;

    // 생성된 머터리얼을 캐싱해놓을 변수값
    private Material crystalMaterial;

    // 클릭하지 않아도 일정 시간 뒤 자동으로 사라지게 하는 시간
    public float defaultAutoRemoveTime = 2;
    private float autoRemoveTime = 2;
    // 이미 클릭되었는지 확인 (중복 클릭 방지)
    private bool isClicked = false;

    // [추가] 클릭 시 커지는 배율과 원래 크기
    public float punchScale = 1.3f;
    private Vector3 originalScale;

    // [추가] 부유/회전 연출 설정값
    public float rotateSpeed = 60f;   // 초당 회전 각도
    public float floatSpeed = 2f;     // 위아래 부유 속도
    public float floatAmount = 0.2f;  // 위아래 부유 높이
    private float baseY;              // 부유 기준 높이
    private bool baseYSet = false;
    private float floatOffset;        // 수정마다 부유 타이밍을 다르게

    // [추가]클릭 시 생성할 파티클 프리팹
    public GameObject clickParticle;


    // 오브젝트가 최초로 생성되었을 때 호출되는 함수
    private void Start()
    {
        autoRemoveTime = defaultAutoRemoveTime;
        // Renderer 컴포넌트 불러오기
        rend = GetComponent<Renderer>();
        // Renderer 머터리얼을 새로 생성
        rend.material = new Material(rend.material);
        // 생성한 머터리얼을 미리 선언해둔 변수에 할당
        crystalMaterial = rend.material;

        // [추가] 원래 크기 저장, 부유 타이밍 랜덤화
        originalScale = transform.localScale;
        floatOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    // 마우스로 오브젝트를 클릭했을 때 호출되는 함수
    void OnMouseDown()
    {
        // 게임이 종료되었을 때 입력이 되지 않도록 방어 코드 작성
        if (GameManager.Instance.isGameOver || isClicked) return;
        // 디졸브 시작
        isClicked = true;
        isBreaking = true;
        // 점수 증가는 GameManager가 담당
        GameManager.Instance.UpdateScore();

        // [추가] 클릭하는 순간 살짝 커지는 연출
        transform.localScale = originalScale * punchScale;

        // [추가] 클릭 위치에 파티클 생성 후 1초 뒤 제거
        if (clickParticle != null)
        {
            GameObject p = Instantiate(clickParticle, transform.position, Quaternion.identity);
            Destroy(p, 1f);
        }
    }

    void Update()
    {
        // [추가] 부유 + 회전 연출 (살아있는 동안 항상 실행)
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
        if (!baseYSet)
        {
            baseY = transform.position.y;
            baseYSet = true;
        }
        Vector3 pos = transform.position;
        pos.y = baseY + Mathf.Sin(Time.time * floatSpeed + floatOffset) * floatAmount;
        transform.position = pos;

        // 수정이 파괴 상태일 때 실행
        if (isBreaking)
        {
            // 시간에 따라 디졸브 값 증가
            dissolveAmount += Time.deltaTime;

            // Shader Graph의 Dissolve 값 변경
            rend.material.SetFloat("_DissolveAmount", dissolveAmount);

            // [추가] 디졸브되는 동안 점점 작아짐
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, Time.deltaTime * 5f);


            // 디졸브가 완료되면 오브젝트 삭제
            if (dissolveAmount >= 2)
            {
                spawner.ReturnToPool(this);
            }
        }
        else
        {
            // 클릭되지 않은 수정은 시간이 지나면 자동으로 사라짐
            autoRemoveTime -= Time.deltaTime;

            if (autoRemoveTime < 0)
            {
                isBreaking = true;
                isClicked = false;
            }
        }
    }

    // 오브젝트가 비활성화될 때 실행되는 함수
    // 오브젝트 내부의 값들을 초기화시킴
    public void OnDisable()
    {
        autoRemoveTime = defaultAutoRemoveTime;
        if (rend == null) return;
        dissolveAmount = 1;
        rend.material.SetFloat("_DissolveAmount", dissolveAmount);
        isBreaking = false;
        isClicked = false;

        // [추가] 연출 상태 초기화
        transform.localScale = originalScale;
        baseYSet = false;
    }
}
