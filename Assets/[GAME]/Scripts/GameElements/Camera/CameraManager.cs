using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : SerializedMonoBehaviour
{
    [SerializeField] private CinemachineCamera _vcam;
    [OdinSerialize] [NonSerialized] private Dictionary<NoiseType, CamNoiseSetting> _camNoiseSettings;

    private CinemachineBasicMultiChannelPerlin _vcNoise;
    private void OnEnable()
    {
        Events.Player.OnDamageTake += OnDamageTake;
        // Events.Player.OnWeaponFire += OnWeaponFire;
    }

    private void Awake()
    {
        _vcNoise = _vcam.GetComponent<CinemachineBasicMultiChannelPerlin>();
    }

    private void OnWeaponFire()
    {
        ShakeCam(NoiseType.WeaponFire).Forget();
    }

    private void OnDamageTake(int damage, int health)
    {
        ShakeCam(NoiseType.DamageTake).Forget();
    }

    private async UniTaskVoid ShakeCam(NoiseType noiseType)
    {
        var setting = _camNoiseSettings[noiseType];

        _vcNoise.AmplitudeGain = setting.Amplitude;
        _vcNoise.FrequencyGain = setting.Frequency;
        
        await UniTask.WaitForSeconds(setting.Duration);
        
        _vcNoise.AmplitudeGain = 0;
        _vcNoise.FrequencyGain = 0;
    } 

    public class CamNoiseSetting
    {
        public float Duration;
        public float Amplitude;
        public float Frequency;
    }

    public enum NoiseType
    {
        WeaponFire,
        DamageTake,
    }
}
