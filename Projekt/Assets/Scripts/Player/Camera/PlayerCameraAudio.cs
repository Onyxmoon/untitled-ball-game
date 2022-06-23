using System;
using System.Linq;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
[RequireComponent(typeof(Camera))]
public class PlayerCameraAudio : MonoBehaviour
{

    private Camera _camera;
    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    private void Start()
    {
        GameManager.Instance.onMusicSpectrumChanged.AddListener(SpectrumChanged);
    }


    private void SpectrumChanged(float[] spectrum)
    {
        var blockSize = spectrum.Length / 2;
        var lowScore = new ArraySegment<float>(spectrum, 0, blockSize).ToArray().Average();
        var highScore = new ArraySegment<float>(spectrum, blockSize, blockSize).ToArray().Average();

        _camera.backgroundColor = new Color(Mathf.Clamp(highScore * 7, 00.01960784f, 1), 
            00.01960784f, 
            Mathf.Clamp(lowScore * 3, 00.01960784f, 1));
    }
}
