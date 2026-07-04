using UnityEngine;

// 物理的な音声波形を生成するスクリプト
public class Oscillator : MonoBehaviour
{
    [Header("Settings")]
    public double frequency = 440.0; // 音の高さ（Hz）
    public float gain = 0.0f;        // 音量（0.0 〜 1.0）※最初は0にしておく

    private double increment;
    private double phase;
    private double sampling_frequency = 48000.0;

    // 音量や高さを外部から変えるためのメソッド
    public void SetStatus(float volume, float pitchMultiplier)
    {
        this.gain = volume * 0.1f; // 音がデカすぎるので少し抑える補正
        this.frequency = 120.0 * pitchMultiplier; // 基本周波数120Hz × 倍率
    }

    // Unityが音を鳴らす瞬間に呼ばれる魔法の関数
    void OnAudioFilterRead(float[] data, int channels)
    {
        increment = frequency * 2.0 * System.Math.PI / sampling_frequency;

        for (int i = 0; i < data.Length; i += channels)
        {
            phase += increment;

            // サイン波（ポーーンという丸い音）を作る計算式
            // Mathf.Sin ではなく System.Math.Sin を使う（高速化のため）
            float value = (float)(this.gain * System.Math.Sin(phase));

            // ステレオ（左・右）両方に書き込む
            data[i] = value;
            if (channels == 2)
            {
                data[i + 1] = value;
            }

            // 波形が大きくなりすぎないようにリセット
            if (phase > (System.Math.PI * 2))
            {
                phase = 0.0;
            }
        }
    }
}