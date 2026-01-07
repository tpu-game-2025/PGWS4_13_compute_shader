using UnityEngine;

public class ComputeShader_Script : MonoBehaviour
{
    [SerializeField] ComputeShader computeShader = default!;

    void Start()
    {
        int x = 8;
        int y = 8;
        ComputeBuffer computeBuffer = new ComputeBuffer(4*x*y, sizeof(float));

        int kernelHandle = computeShader.FindKernel("CSMain");
        computeShader.SetBuffer(kernelHandle, "Result", computeBuffer);
        computeShader.Dispatch(kernelHandle, x/8, y/8, 1);

        float[] result = new float[4 * x * y];
        computeBuffer.GetData(result);
        computeBuffer.Release();

        for (int i = 0; i < x; i++)
        {
            for (int j = 0; j < y; j++)
            {
                float cs_x = result[4 * (i + j * x) + 0];
                float cs_z = result[4 * (i + j * x) + 2] * 15.0f;
                float cs_y = result[4 * (i + j * x) + 1] * 15.0f;
                var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.position = new Vector3(cs_x, cs_y, cs_z);
                cube.transform.localScale = Vector3.one * 0.9f;
            }
        }
    }
}
