using System;
using System.Linq;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
[RequireComponent(typeof(Camera))]
public class MenuCameraAudio : MonoBehaviour
{
    private Camera _camera;
    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    public void SpectrumChanged(float[] spectrum)
    {
        var blockSize = spectrum.Length / 2;
        var lowScore = new ArraySegment<float>(spectrum, 0, blockSize).ToArray().Average();
        var highScore = new ArraySegment<float>(spectrum, blockSize, blockSize).ToArray().Average();

        _camera.backgroundColor = new Color(Mathf.Clamp(highScore * 8, 00.01960784f, 1), 
            00.01960784f, 
            Mathf.Clamp(lowScore * 1.5f, 00.01960784f, 1));
    }
}
