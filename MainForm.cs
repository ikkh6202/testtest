using System;
using System.Collections.Generic;
using System.Windows.Forms;
using NAudio.CoreAudioApi;

namespace StereoBalanceApp
{
    public partial class MainForm : Form
    {
        private readonly List<MMDevice> renderDevices = new List<MMDevice>();
        private MMDevice? selectedOutputDevice;
        private AudioEndpointVolume? endpointVolume;
        private volatile float leftGain = 1f;
        private volatile float rightGain = 1f;
        private volatile float masterGain = 1f; // 전체 음량 (0.0 ~ 1.0)
        private float? initialMasterVolume = null; // 초기 마스터 볼륨 저장

        public MainForm()
        {
            InitializeComponent();
            trackLeft.ValueChanged += (_, __) => UpdateGains();
            trackRight.ValueChanged += (_, __) => UpdateGains();
            trackMaster.ValueChanged += (_, __) => UpdateGains();
            UpdateGains();
            LoadOutputDevices();
            comboOutput.SelectedIndexChanged += (_, __) => OnOutputDeviceChanged();
            OnOutputDeviceChanged();
        }

        private void LoadOutputDevices()
        {
            using var enumerator = new MMDeviceEnumerator();
            var defaultDevice = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            var devices = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);

            int defaultIndex = -1;
            foreach (var device in devices)
            {
                int index = comboOutput.Items.Add(new OutputDeviceItem(device));
                renderDevices.Add(device);
                if (device.ID == defaultDevice.ID)
                    defaultIndex = index;
            }

            if (comboOutput.Items.Count > 0)
                comboOutput.SelectedIndex = defaultIndex >= 0 ? defaultIndex : 0;
        }

        private void OnOutputDeviceChanged()
        {
            if (comboOutput.SelectedItem is not OutputDeviceItem selected)
                return;

            try
            {
                selectedOutputDevice = selected.Device;
                
                // 기존 엔드포인트 볼륨 해제
                if (endpointVolume != null)
                {
                    // 원래 볼륨으로 복원
                    RestoreOriginalVolume();
                    endpointVolume = null;
                    initialMasterVolume = null; // 초기값도 리셋
                }

                // 새로운 장치의 엔드포인트 볼륨 가져오기
                endpointVolume = selectedOutputDevice.AudioEndpointVolume;
                
                if (endpointVolume != null)
                {
                    // 채널 수 확인 (스테레오인지)
                    int channelCount = endpointVolume.Channels.Count;
                    if (channelCount >= 2)
                    {
                        // 현재 마스터 볼륨을 초기값으로 저장 (처음 한 번만)
                        if (!initialMasterVolume.HasValue)
                        {
                            initialMasterVolume = endpointVolume.MasterVolumeLevelScalar;
                        }
                        
                        // 현재 채널 볼륨을 초기값으로 리셋
                        float baseVolume = initialMasterVolume.Value;
                        endpointVolume.Channels[0].VolumeLevelScalar = baseVolume;
                        endpointVolume.Channels[1].VolumeLevelScalar = baseVolume;
                        
                        UpdateGains();
                        lblStatus.Text = $"정상 작동 중... (장치: {selectedOutputDevice.FriendlyName})";
                    }
                    else
                    {
                        lblStatus.Text = "경고: 선택한 장치는 스테레오를 지원하지 않습니다.";
                    }
                }
                else
                {
                    lblStatus.Text = "오류: 선택한 장치의 볼륨을 제어할 수 없습니다.";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"오류: {ex.Message}";
            }
        }

        private void UpdateGains()
        {
            leftGain = trackLeft.Value / 100f;
            rightGain = trackRight.Value / 100f;
            masterGain = trackMaster.Value / 100f;
            
            if (lblLeftValue != null)
                lblLeftValue.Text = $"{trackLeft.Value}%";
            if (lblRightValue != null)
                lblRightValue.Text = $"{trackRight.Value}%";
            if (lblMasterValue != null)
                lblMasterValue.Text = $"{trackMaster.Value}%";

            // 오디오 엔드포인트 볼륨을 직접 조절
            ApplyStereoBalance();
        }

        private void ApplyStereoBalance()
        {
            if (endpointVolume == null || !initialMasterVolume.HasValue)
                return;

            try
            {
                int channelCount = endpointVolume.Channels.Count;
                
                // 초기 마스터 볼륨을 기준으로 사용 (마스터 볼륨 변경에 영향받지 않음)
                float baseVolume = initialMasterVolume.Value;
                
                if (channelCount >= 2)
                {
                    // 전체 음량 × 왼쪽 비율 × 초기 마스터 볼륨
                    float leftVolume = Math.Max(0f, Math.Min(1f, baseVolume * masterGain * leftGain));
                    endpointVolume.Channels[0].VolumeLevelScalar = leftVolume;
                    
                    // 전체 음량 × 오른쪽 비율 × 초기 마스터 볼륨
                    float rightVolume = Math.Max(0f, Math.Min(1f, baseVolume * masterGain * rightGain));
                    endpointVolume.Channels[1].VolumeLevelScalar = rightVolume;
                }
            }
            catch (Exception ex)
            {
                // 볼륨 조절 중 오류 발생 시 무시 (장치가 지원하지 않을 수 있음)
                System.Diagnostics.Debug.WriteLine($"볼륨 조절 오류: {ex.Message}");
            }
        }

        private void RestoreOriginalVolume()
        {
            if (endpointVolume == null || !initialMasterVolume.HasValue)
                return;

            try
            {
                int channelCount = endpointVolume.Channels.Count;
                
                if (channelCount >= 2)
                {
                    // 초기 마스터 볼륨으로 복원
                    float baseVolume = initialMasterVolume.Value;
                    endpointVolume.Channels[0].VolumeLevelScalar = baseVolume;
                    endpointVolume.Channels[1].VolumeLevelScalar = baseVolume;
                }
            }
            catch
            {
                // 복원 실패 시 무시
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 원래 볼륨으로 복원
            RestoreOriginalVolume();
            
            foreach (var device in renderDevices)
                device.Dispose();
            
            base.OnFormClosing(e);
        }

        private sealed class OutputDeviceItem
        {
            public OutputDeviceItem(MMDevice device)
            {
                Device = device;
            }

            public MMDevice Device { get; }

            public override string ToString()
            {
                return Device.FriendlyName;
            }
        }
    }
}
