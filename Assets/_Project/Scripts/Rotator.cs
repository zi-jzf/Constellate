using UnityEngine;

public class Rotator : MonoBehaviour
{
    [Header("Settings")]
    // 基本の回転軸（例：(0, 1, 0)ならY軸回転）
    public Vector3 rotationAxis = new Vector3(0, 1, 0);

    // 回転スピードの倍率（これをスライダーで変えると楽）
    [Range(0, 500)] public float rotationSpeed = 30f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 軸 × スピード × 時間
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
    }
}
