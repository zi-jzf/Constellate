using UnityEngine;
using System.Collections.Generic;

public class ConstellationManager : MonoBehaviour
{
    [Header("Settings")]
    public LineRenderer lineRenderer; // 線を描くコンポーネント

    // 生まれた星を順番に管理するリスト
    private List<Transform> _stars = new List<Transform>();

    void Update()
    {
        // 毎フレーム線の位置を更新する
        // (星が物理演算などで動いても線がついてくるようにするため)
        if (lineRenderer != null && _stars.Count > 0)
        {
            lineRenderer.positionCount = _stars.Count;

            for (int i = 0; i < _stars.Count; i++)
            {
                // 星が削除されていたらリストから消す（エラー防止）
                if (_stars[i] == null)
                {
                    _stars.RemoveAt(i);
                    i--;
                    continue;
                }

                // 線の頂点を星の位置に合わせる
                lineRenderer.SetPosition(i, _stars[i].position);
            }
        }
    }

    // 星が生まれたらこの関数を呼ぶ
    public void AddStar(GameObject starObj)
    {
        if (starObj != null)
        {
            _stars.Add(starObj.transform);
        }
    }
}