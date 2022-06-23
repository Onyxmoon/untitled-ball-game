using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
/// <summary>
/// @Author Philipp Borucki
/// Inspired by minim for P5 and Algorithmic Beat Mapping in Unity by Jesse
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AudioAnalyzer : MonoBehaviour
{
    private AudioSource _audioSource;

    private long _lastTempo, _currentTempo, _differenceTempo, _entries, _score;

    #region Attributes and properties

    #region Configuration

    // FFT configuration
    public int windowSize = 1024;
    private int _sampleRate = 44100;
    private const int BandCount = 12;
    public float sensitivityThreshold = 0.1f;

    // Blip configuration
    private const int BlipDelayLength = 16;
    private int[] _blipDelay;

    private int _timeSinceLastBeat = 0;

    private float _framePeriod;

    #endregion

    #region Data arrays

    private const int MaxColumns = 120;
    private float[] _spectrum;
    private float[] _previousSpectrum;
    private float[] _averages;
    private float[] _autoCorrelatedValues;
    private float[] _onSets;
    private float[] _scoreValues;
    private float[] _doBeats;
    private int _timeIndexCircularBuffer = 0;

    #endregion

    #region Autocorrelation config

    private const int MaxLag = 100;
    private float alpha;
    private const float Decay = 0.996f;

    private Autocorrelation _autocorrelation;

#endregion

    #endregion

    #region Events

    [Header("Events")] 
    public UnityEvent onBeat = new();
    public UnityEvent<float[]> onSpectrumChanged = new();

    #endregion

    #region Control flow

    private void OnEnable()
    {
        PrepareDataArrays();

        _audioSource = GetComponent<AudioSource>();

        _framePeriod = (float) windowSize / (float) _sampleRate;

        _previousSpectrum = new float[BandCount];

        for (var i = 0; i < BandCount; ++i) _previousSpectrum[i] = 100.0f;

        _autocorrelation = new Autocorrelation(MaxLag, Decay, _framePeriod, GetBandWidth());

        _lastTempo = GetCurrentTimeInMilliseconds();
    }

    private void Update()
    {
        if (_audioSource.isPlaying)
        {
            _sampleRate = _audioSource.clip.frequency;
            _audioSource.GetSpectrumData(_spectrum, 0, FFTWindow.BlackmanHarris);
            CalculateAndUpdateAverages(_spectrum);
            onSpectrumChanged.Invoke(_averages);
            
            float onSet = 0;
            for (int i = 0; i < BandCount; i++)
            {
                var specVal =
                    Math.Max(-100.0f,
                        20.0f * (float) Math.Log10(_averages[i]) + 160); // dB value of band
                specVal *= 0.025f;
                var dbInc = specVal - _previousSpectrum[i];
                _previousSpectrum[i] = specVal;
                onSet += dbInc;
            }

            _onSets[_timeIndexCircularBuffer] = onSet;
            
            _autocorrelation.NewValue(onSet);

            var amplitudeMax = 0.0f;
            var tempopd = 0;
            for (int i = 0; i < MaxLag; ++i)
            {
                var acVal = (float) Math.Sqrt(_autocorrelation.GetAutocorrelation(i));
                if (acVal > amplitudeMax)
                {
                    amplitudeMax = acVal;
                    tempopd = i;
                }

                _autoCorrelatedValues[MaxLag - 1 - i] = acVal;
            }
            
            var sMax = -999999f;
            var sMaxiX = 0;
            alpha = 100 * sensitivityThreshold;
            
            for (var i = tempopd / 2; i < Math.Min(MaxColumns, 2 * tempopd); ++i)
            {
                var score = onSet + _scoreValues[(_timeIndexCircularBuffer - i + MaxColumns) % MaxColumns] -
                            alpha * (float) Math.Pow(Math.Log((float) i / (float) tempopd), 2);
                if (score > sMax)
                {
                    sMax = score;
                    sMaxiX = i;
                }
            }

            _scoreValues[_timeIndexCircularBuffer] = sMax;

            var sMin = _scoreValues[0];
            for (int i = 0; i < MaxColumns; ++i)
                if (_scoreValues[i] < sMin)
                    sMin = _scoreValues[i];
            for (var i = 0; i < MaxColumns; ++i)
                _scoreValues[i] -= sMin;
            
            // Find a blip
            sMax = _scoreValues[0];
            sMaxiX = 0;
            for (var i = 0; i < MaxColumns; ++i)
            {
                if (_scoreValues[i] > sMax)
                {
                    sMax = _scoreValues[i];
                    sMaxiX = i;
                }
            }
            
            _doBeats[_timeIndexCircularBuffer] = 0;
            ++_timeSinceLastBeat;

            if (sMaxiX == _timeIndexCircularBuffer)
            {
                if (_timeSinceLastBeat > tempopd / 4)
                {
                    onBeat.Invoke();
                    _blipDelay[0] = 1;
                    _doBeats[_timeIndexCircularBuffer] = 1;
                    _timeSinceLastBeat = 0;
                }
            }
            
            if (++_timeIndexCircularBuffer == MaxColumns)
                _timeIndexCircularBuffer = 0;
        }
    }

    #endregion

    #region Audio processing

    public float GetBandWidth()
    {
        return (2f / (float) windowSize) * (_sampleRate / 2f);
    }

    public int FrequencyToIndex(int freq)
    {
        // frequency lower than the spectrum[0] bandwidth
        if (freq < GetBandWidth() / 2)
            return 0;
        // frequency lower than the spectrum[512] bandwidth
        if (freq > _sampleRate / 2 - GetBandWidth() / 2)
            return (windowSize / 2);
        
        var fraction = (float) freq / (float) _sampleRate;
        var i = (int) Math.Round(windowSize * fraction);
        return i;
    }

    public void CalculateAndUpdateAverages(float[] data)
    {
        for (int i = 0; i < 12; i++)
        {
            float avg = 0;
            int lowFreq;
            if (i == 0)
                lowFreq = 0;
            else
                lowFreq = (int) ((_sampleRate / 2) / (float) Math.Pow(2, 12 - i));
            var hiFreq = (int) ((_sampleRate / 2) / (float) Math.Pow(2, 11 - i));
            var lowBound = FrequencyToIndex(lowFreq);
            var hiBound = FrequencyToIndex(hiFreq);
            for (var j = lowBound; j <= hiBound; j++)
            {
                
                avg += data[j];
            }
            
            avg /= (hiBound - lowBound + 1);
            _averages[i] = avg;
        }
    }

    #endregion

    #region Utilities

    
    private void PrepareDataArrays()
    {
        _blipDelay = new int[BlipDelayLength];
        _onSets = new float[MaxColumns];
        _scoreValues = new float[MaxColumns];
        _doBeats = new float[MaxColumns];
        _spectrum = new float[windowSize];
        _averages = new float[12];
        _autoCorrelatedValues = new float[MaxLag];
        alpha = 100 * sensitivityThreshold;
    }
    private static long GetCurrentTimeInMilliseconds()
    {
        var milliseconds = System.DateTime.Now.Ticks / System.TimeSpan.TicksPerMillisecond;
        return milliseconds;
    }
    
    public int GetAverageTempo()
    {
        _currentTempo = GetCurrentTimeInMilliseconds();
        _differenceTempo = _currentTempo - _lastTempo;
        _lastTempo = _currentTempo;
        _score += _differenceTempo;
        _entries++;

        var average = (int) (_score / _entries);

        return average;
    }
    
    private float Map(float s, float a1, float a2, float b1, float b2)
    {
        return b1 + (s - a1) * (b2 - b1) / (a2 - a1);
    }

    public float Constrain(float value, float inclusiveMinimum, float inclusiveMaximum)
    {
        if (value >= inclusiveMinimum)
        {
            if (value <= inclusiveMaximum)
            {
                return value;
            }

            return inclusiveMaximum;
        }

        return inclusiveMinimum;
    }

    private double[] ToDoubleArray(IReadOnlyList<float> arr)
    {
        if (arr == null)
            return null;
        var n = arr.Count;
        var ret = new double[n];
        for (var i = 0; i < n; i++)
        {
            ret[i] = (float) arr[i];
        }

        return ret;
    }

    #endregion
    
    private class Autocorrelation
    {
        private readonly int _delayLength;
        private readonly float _decay;
        private readonly float[] _delays;
        private readonly float[] _outputs;
        private int _index;

        private readonly float[] _bpms;
        private readonly float[] _weight;
        private const float LowerLimitBpm = 120f;

        public Autocorrelation(int len, float alpha, float framePeriod, float bandwidth)
        {
            _decay = alpha;
            _delayLength = len;
            _delays = new float[_delayLength];
            _outputs = new float[_delayLength];
            _index = 0;
            
            _bpms = new float[_delayLength];
            _weight = new float[_delayLength];
            for (int i = 0; i < _delayLength; ++i)
            {
                _bpms[i] = 60.0f / (framePeriod * i);
                _weight[i] = (float) Math.Exp(-0.5f * Math.Pow(Math.Log(_bpms[i] / LowerLimitBpm) 
                                                                      / Math.Log(2.0f) / bandwidth, 2.0f));
            }
        }

        public void NewValue(float val)
        {
            _delays[_index] = val;
            
            for (int i = 0; i < _delayLength; ++i)
            {
                int delix = (_index - i + _delayLength) % _delayLength;
                _outputs[i] += (1 - _decay) * (_delays[_index] * _delays[delix] - _outputs[i]);
            }

            if (++_index == _delayLength)
                _index = 0;
        }
        
        public float GetAutocorrelation(int del)
        {
            var weightedOutput = _weight[del] * _outputs[del];
            return weightedOutput;
        }

        public float AvgBpm()
        {
            float sum = 0;
            for (int i = 0; i < _bpms.Length; ++i)
            {
                sum += _bpms[i];
            }

            return sum / _delayLength;
        }
    }

    
}