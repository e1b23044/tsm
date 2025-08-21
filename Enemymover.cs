using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    public float moveSpeed = 2f;       // 移動速度
    public float moveDistance = 5f;    // 往復距離（中心からの距離）

    private Vector3 startPosition;
    private int direction = 1;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // 前後に移動（Z軸方向）
        transform.Translate(Vector3.forward * direction * moveSpeed * Time.deltaTime);

        // 範囲を超えたら反転
        if (Vector3.Distance(transform.position, startPosition) >= moveDistance)
        {
            direction *= -1;
            FlipRotation();
        }
    }

    void FlipRotation()
    {
        transform.Rotate(0, 180, 0); // 方向反転（Y軸回転）
    }
}
