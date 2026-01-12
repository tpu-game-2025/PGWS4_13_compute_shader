using UnityEngine;

public class MyBestMonoBehaviourScript : MonoBehaviour
{
    public ComputeShader computeShader;

    RenderTexture rt;
    int kernel;

    void Start()
    {
        // RenderTexture 作成
        rt = new RenderTexture(256, 256, 0);
        rt.enableRandomWrite = true;
        rt.Create();

        // Kernel 取得
        kernel = computeShader.FindKernel("CSMain");

        // ComputeShader に Texture を渡す
        computeShader.SetTexture(kernel, "Result", rt);

        // 表示用（このオブジェクトのマテリアルに貼る）
        GetComponent<Renderer>().material.mainTexture = rt;
    }

    void Update()
    {
        // 時間を渡す
        computeShader.SetFloat("_TimeValue", Time.time);

        // 実行
        computeShader.Dispatch(kernel, 256 / 8, 256 / 8, 1);
    }
}
