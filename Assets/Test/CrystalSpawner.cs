using UnityEngine;
using System.Collections.Generic;
using System.Linq;

// 필요한 만큼의 오브젝트를 미리 만들어놓고 꺼내서 사용할 수 있게 해주는 스크립트

// 크리스탈 생성+풀링
public class CrystalSpawner : MonoBehaviour
{
    // 복제할 원본 수정 프리팹
    public Crystal crystalPrefab;

    // 미리 만들어 둔 수정들을 담아 두는 풀
    private List<Crystal> pool = new List<Crystal>();

    // 미리 만들어 둘 수정 개수
    public int poolSize = 20;

    // 수정이 생성될 X, Z 범위
    public float rangeX = 5f;
    public float rangeZ = 5f;

    // 수정 생성 간격(초)
    public float spawnInterval = 1f;

    // 마지막 생성 이후 흐른 시간. private이지만 인스펙터에서 확인 가능
    [SerializeField]
    private float timer;

    void Start()
    {
        // 풀 초기화. 미리 만들어 두고 꺼 둠
        for (int i = 0; i < poolSize; i++)
        {
            Crystal obj = Instantiate(crystalPrefab);
            obj.gameObject.SetActive(false);
            pool.Add(obj);
        }
    }

    void Update()
    {
        // 게임이 종료되면 생성하지 않음
        if (GameManager.Instance.isGameOver) return;

        // 시간 누적
        timer += Time.deltaTime;

        // 간격마다 수정 생성 후 타이머 초기화
        if (timer >= spawnInterval)
        {
            Spawn();
            timer = 0f;
        }
    }

    void Spawn()
    {
        // 풀에서 수정 하나 꺼내오기
        Crystal obj = GetFromPool();

        // 랜덤한 위치 지정 (Y는 1로 고정)
        float x = Random.Range(-rangeX, rangeX);
        float z = Random.Range(-rangeZ, rangeZ);

        obj.transform.position = new Vector3(x, 1f, z);
        obj.transform.rotation = Quaternion.identity;

        // 여기서 스포너 참조 주입
        obj.GetComponent<Crystal>().spawner = this;
    }

    // 풀에서 꺼져 있는 수정을 찾아 꺼내오는 함수
    Crystal GetFromPool()
    {
        for (int i = 0; i < pool.Count(); i++)
        {
            Crystal crystal = pool[i];
            // 꺼져 있는(재사용 가능한) 수정이면 켜서 반환
            if (!crystal.gameObject.activeInHierarchy)
            {
                crystal.gameObject.SetActive(true);
                return crystal;
            }
        }

        // 전부 사용 중이면 새로 만들어 추가
        Crystal newObj = Instantiate(crystalPrefab);
        pool.Add(newObj);
        return newObj;
    }

    // 다 사용한 수정을 풀로 되돌리는 함수
    public void ReturnToPool(Crystal obj)
    {
        // 삭제하지 않고 꺼 두어 재사용
        obj.gameObject.SetActive(false);
    }

    // 씬에서 스포너를 선택하면 생성 범위를 초록 박스로 표시 (실행에는 영향 없음)
    private void OnDrawGizmosSelected()
    {
        {
            // 기즈모의 색상 지정 (약간 투명한 초록색 선)
            Gizmos.color = new Color(0f, 1f, 0f, 0.8f);

            // 스폰 사각형의 중심점 (생성 시의 고정 Y값 1f을 활용)
            Vector3 center = new Vector3(transform.position.x, 1f, transform.position.z);

            // 사각형의 전체 가로, 세로 크기 (Range는 중심에서의 반지름 개념이므로 * 2)
            Vector3 size = new Vector3(rangeX * 2f, 0.1f, rangeZ * 2f);

            // 선으로 된 박스 그리기
            Gizmos.DrawWireCube(center, size);

        }
    }
}