using BulletTime.Nebula;
using UnityEngine;
using UnityEngine.UI;

namespace BulletTime
{
    class IngameUI
    {
        public static string CurrentStatus = "";
        private static Slider slider;
        private static Text sliderText;
        private static Text stateMessage;
        private static UIToggle backgroundSaveToggle;

        // 右下角的時間速度控制
        private static GameObject timeTextGo;
        private static GameObject infoTextGo;
        private static Text infoText; // Show the current (stored) gameTick
        private static Text speedRatioText;
        private static Text frameSpeedText;
        private static readonly GameObject[] speedBtnGo = new GameObject[3];

        public static string FormatFrameRate(double fps) => fps < 10.0 ? $"{fps:0.00}F/s" : $"{fps:0.#}F/s";

        // 当前有效速度：整体 UPS × (1 - SkipRatio)，暂停为 0（两轨道叠加时仍反映真实速度）
        private static double EffectiveFrameRate()
        {
            if (GameStateManager.Pause) return 0.0;
            double ups = FPSController.instance != null && FPSController.instance.fixUPS > 0.0 ? FPSController.instance.fixUPS : 60.0;
            return ups * (1.0 - GameStateManager.SkipRatio);
        }

        public static void Dispose()
        {
            if (slider != null)
            {
                slider.onValueChanged.RemoveAllListeners();
                GameObject.Destroy(slider.gameObject);
            }
            slider = null;
            sliderText = null;
            if (stateMessage != null)
            {
                GameObject.Destroy(stateMessage.transform.parent.gameObject);
                stateMessage = null;
            }
            if (backgroundSaveToggle != null)
            {
                GameObject.Destroy(backgroundSaveToggle.transform.parent.gameObject);
                backgroundSaveToggle = null;
            }

            timeTextGo = null;
            for (int i = 0; i < speedBtnGo.Length; i++)
            {
                GameObject.Destroy(speedBtnGo[i]);
                speedBtnGo[i] = null;
            }
            GameObject.Destroy(infoTextGo);
            infoTextGo = null;
            infoText = null;
            if (frameSpeedText != null)
            {
                GameObject.Destroy(frameSpeedText.gameObject);
            }
            frameSpeedText = null;
            if (speedRatioText != null) // 不能用 ?. ：对已销毁对象会绕过 Unity null 判断
            {
                GameObject.Destroy(speedRatioText.gameObject);
            }
            speedRatioText = null;
        }

        public static void Init()
        {
            try
            {
                if (slider == null)
                {
                    bool oldUIflag = GameConfig.gameVersion < new Version(0, 10, 34);

                    // Set slider
                    GameObject sliderGo = UIRoot.instance.optionWindow.audioVolumeComp.transform.gameObject;
                    Transform cpuPanel = UIRoot.instance.uiGame.statWindow.performancePanelUI.cpuActiveButton.gameObject.transform.parent;
                    sliderGo = GameObject.Instantiate(sliderGo, cpuPanel);
                    sliderGo.name = "RealTickRatioSlider";
                    sliderGo.transform.localPosition = cpuPanel.Find("title-text").localPosition + new Vector3(-120, 1, 0);
                    slider = sliderGo.GetComponent<Slider>();
                    sliderText = sliderGo.GetComponentInChildren<Text>();
                    slider.minValue = 0f;
                    slider.maxValue = 100f;
                    slider.wholeNumbers = true;
                    slider.value = BulletTimePlugin.StartingSpeed.Value;
                    slider.onValueChanged.AddListener(value => OnSliderChange(value));
                    OnSliderChange(slider.value);

                    if (oldUIflag)
                    {
                        // Set toggle
                        GameObject checkBoxWithText = UIRoot.instance.optionWindow.vsyncComp.transform.parent.gameObject;
                        Transform dataPanel = UIRoot.instance.uiGame.statWindow.performancePanelUI.dataActiveButton.gameObject.transform.parent;
                        GameObject backgroundSaveGo = GameObject.Instantiate(checkBoxWithText, dataPanel);
                        backgroundSaveGo.name = "Background autosave toggle";
                        backgroundSaveGo.transform.localPosition = new Vector3(250, 390, 0);
                        GameObject.Destroy(backgroundSaveGo.GetComponent<Localizer>());
                        Text text_local = backgroundSaveGo.GetComponent<Text>();
                        //text_local.font = text_factory.font;
                        text_local.fontSize = 14;
                        text_local.text = "Background autosave".Translate();

                        backgroundSaveToggle = backgroundSaveGo.GetComponentInChildren<UIToggle>();
                        backgroundSaveToggle.transform.localPosition = new Vector3(65, -20, 0);
                        backgroundSaveToggle.isOn = GameSave_Patch.isEnabled;
                        backgroundSaveToggle.toggle.onValueChanged.AddListener(OnAutosaveToggleChange);
                    }
                    else // 0.10.34 and above version
                    {
                        Transform dataPanel = UIRoot.instance.uiGame.statWindow.performancePanelUI.dataActiveButton.gameObject.transform.parent;
                        GameObject textGo = UIRoot.instance.uiGame.statWindow.performancePanelUI.cpuValueText1.gameObject;
                        GameObject checkBoxGo = UIRoot.instance.optionWindow.vsyncComp.transform.gameObject;

                        GameObject group = new("[BulletTime]Background autosave toggle");
                        group.transform.SetParent(dataPanel);
                        group.transform.localPosition = new Vector3(260, 390, 0);
                        group.transform.localScale = Vector3.one;

                        GameObject backgroundSaveGo = GameObject.Instantiate(checkBoxGo, group.transform);
                        backgroundSaveGo.transform.localPosition = new Vector3(0, 0, 0);
                        backgroundSaveToggle = backgroundSaveGo.GetComponent<UIToggle>();
                        backgroundSaveToggle.isOn = GameSave_Patch.isEnabled;
                        backgroundSaveToggle.toggle.onValueChanged.AddListener(OnAutosaveToggleChange);

                        GameObject backgroundSaveTextGo = GameObject.Instantiate(textGo, group.transform);
                        backgroundSaveTextGo.transform.localPosition = new Vector3(-60, 0, 0);
                        GameObject.Destroy(backgroundSaveTextGo.GetComponent<Localizer>());
                        Text backgroundSaveText = backgroundSaveTextGo.GetComponent<Text>();
                        backgroundSaveText.fontSize = 12;
                        backgroundSaveText.text = "Background\nautosave".Translate();
                    }
                }
                // Only host can have control slider
                slider.gameObject.SetActive(!NebulaCompat.IsClient);
                GameStateManager.ManualPause = false;
                SetHotkeyPauseMode(false);
            }
            catch (System.Exception e)
            {
                Log.Warn("IngameUI fail! error:\n" + e);
            }

            try
            {
                if (timeTextGo == null)
                {
                    timeTextGo = GameObject.Find("UI Root/Overlay Canvas/In Game/Game Menu/time-text");
                    timeTextGo.SetActive(true);

                    // Create pause, resume and speedup button
                    RectTransform prefab = GameObject.Find("UI Root/Overlay Canvas/In Game/Game Menu/button-1-bg").GetComponent<RectTransform>();
                    Vector3 newPos = prefab.localPosition;
                    newPos.x += 35f + 5f;
                    newPos.y -= 20f - 13f;
                    for (int i = 0; i  < 3; i++)
                    {
                        var go = GameObject.Instantiate<RectTransform>(prefab, timeTextGo.transform.parent);
                        go.localScale = new Vector3(0.35f, 0.35f, 0.35f);
                        go.localPosition = newPos;
                        newPos.x += 22f;

                        var btn = go.GetComponent<UIButton>();
                        btn.OnPointerDown(null);
                        btn.OnPointerEnter(null);
                        btn.data = i;
                        btn.onClick += OnSpeedButtonClick;

                        Sprite iconSprite = null;
                        switch (i)
                        {
                            case 0: // Sprite Path: "ui/textures/sprites/icons/pause-icon"
                                iconSprite = UIRoot.instance.uiGame.researchQueue.pauseButton.gameObject.transform.Find("icon").GetComponent<Image>().sprite;
                                btn.tips.tipTitle = go.name = "Pause".Translate();
                                btn.tips.tipText = "Toggle tactical pause mode".Translate();
                                break;

                            case 1: // Sprite Path: "ui/textures/sprites/icons/resume-icon"
                                iconSprite = UIRoot.instance.uiGame.researchQueue.resumeButton.gameObject.transform.Find("icon").GetComponent<Image>().sprite;
                                btn.tips.tipTitle = go.name = "Resume".Translate();
                                btn.tips.tipText = "Reset game speed back to 1x".Translate();
                                break;


                            case 2: // Sprite Path: "ui/textures/sprites/test/next-icon-2"
                                iconSprite = Resources.Load<Sprite>("ui/textures/sprites/test/next-icon-2");
                                btn.tips.tipTitle = go.name = "SpeedUp".Translate();
                                btn.tips.tipText = string.Format("Left click to increase game speed\nRight click to set to max ({0}x)".Translate(), BulletTimePlugin.MaxSpeedupScale.Value);
                                btn.onRightClick += OnSpeedupButtonRightClcik;
                                break;
                        }
                        go.Find("button-1/icon").GetComponent<Image>().sprite = iconSprite;
                        speedBtnGo[i] = go.gameObject;
                    }

                    // Create info text
                    infoTextGo = GameObject.Instantiate(timeTextGo, timeTextGo.transform.parent);
                    infoTextGo.name = "pause info-text";
                    infoText = infoTextGo.GetComponent<Text>();
                    infoText.text = "Pause".Translate();
                    infoText.enabled = true;
                    infoTextGo.SetActive(false);

                    // Create speed ratio text and reduce realTime text width
                    var realTimeTextGo = GameObject.Find("UI Root/Overlay Canvas/In Game/Game Menu/real-time-text");
                    var rectTransfrom = (RectTransform)realTimeTextGo.transform;
                    rectTransfrom.sizeDelta = new Vector2(50, rectTransfrom.sizeDelta.y); // Reduce button width
                    var ratioGo = GameObject.Instantiate(realTimeTextGo, realTimeTextGo.transform.parent);
                    ratioGo.name = "speed ratio-text";
                    ratioGo.transform.localPosition += new Vector3(0, 15f);
                    GameObject.Destroy(ratioGo.GetComponent<UIButton>()); // Remove the time format toggle
                    ratioGo.SetActive(true);
                    speedRatioText = ratioGo.GetComponent<Text>();
                    // 帧速度文本：加速按钮下方、靠左对齐（倍率保持上游原位置，避免与时长/时钟重叠）
                    var frameGo = GameObject.Instantiate(realTimeTextGo, realTimeTextGo.transform.parent);
                    frameGo.name = "frame speed-text";
                    GameObject.Destroy(frameGo.GetComponent<UIButton>());
                    frameGo.SetActive(true);
                    frameSpeedText = frameGo.GetComponent<Text>();
                    var frameRect = (RectTransform)frameGo.transform;
                    frameRect.sizeDelta = new Vector2(110f, frameRect.sizeDelta.y);
                    frameRect.pivot = new Vector2(0f, 0.5f);
                    frameSpeedText.alignment = TextAnchor.MiddleLeft;
                    if (speedBtnGo[0] != null)
                        frameGo.transform.localPosition = speedBtnGo[0].transform.localPosition + new Vector3(-16f, -22f);

                    // Make sure time text stays on top
                    timeTextGo.transform.SetAsLastSibling();
                    realTimeTextGo.transform.SetAsLastSibling();

                    // Make screenshot button little higher to avoid overlap
                    var screenshotGo = GameObject.Find("UI Root/Overlay Canvas/In Game/Game Menu/button-screenshot");
                    screenshotGo.transform.localPosition = new Vector2(-28, 75);
                }
                // Test: Let client has speedUp button enable
                // speedBtnGo[2].SetActive(!NebulaCompat.IsClient);
                SetSpeedRatioText();
            }
            catch (System.Exception e)
            {
                Log.Warn("Game Menu button UI fail! error:\n" + e);
            }
        }

        private static void OnSpeedButtonClick(int mode)
        {
            switch (mode)
            {
                case 0: // Pause
                    OnKeyPause();
                    break;

                case 1: // Resume                    
                    if (GameStateManager.Pause) OnKeyPause();
                    else // 如果不在暫停狀態, 則回復至普通速度
                    {
                        FPSController.SetFixUPS(0);
                        if (NebulaCompat.IsMultiplayerActive && NebulaCompat.SyncUps)
                        {
                            if (NebulaCompat.IsClient) NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.SpeedReset);
                            else NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.SpeedSet);
                        }
                    }
                    break;

                case 2: // SpeedUp
                    if (GameStateManager.Pause)
                    {
                        // If it is in pause state, resume
                        OnKeyPause();
                    }
                    else if (FPSController.instance.fixUPS == 0.0)
                    {
                        FPSController.SetFixUPS(120.0);
                        if (NebulaCompat.IsMultiplayerActive && NebulaCompat.SyncUps)
                        {
                            if (NebulaCompat.IsClient) NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.SpeedUp);
                            else NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.SpeedSet);
                        }
                    }
                    else if (FPSController.instance.fixUPS < 60.0 * BulletTimePlugin.MaxSpeedupScale.Value)
                    {
                        FPSController.SetFixUPS(FPSController.instance.fixUPS + 60.0);
                        if (NebulaCompat.IsMultiplayerActive && NebulaCompat.SyncUps)
                        {
                            if (NebulaCompat.IsClient) NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.SpeedUp);
                            else NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.SpeedSet);
                        }
                    }
                    break;
            }
            SetSpeedRatioText();
        }

        private static void OnSpeedupButtonRightClcik(int _)
        {
            if (GameStateManager.Pause)
            {
                // If it is in pause state, resume
                OnKeyPause();
            }
            FPSController.SetFixUPS(60.0 * BulletTimePlugin.MaxSpeedupScale.Value);
            SetSpeedRatioText();

            if (NebulaCompat.IsMultiplayerActive && NebulaCompat.SyncUps)
            {
                if (NebulaCompat.IsClient) NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.SpeedMax);
                else NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.SpeedSet);
            }
        }

        public static void SetSpeedRatioText()
        {
            if (NebulaCompat.IsClient) // 客戶端的UPS是跟隨主機隨時在變動的, 因此不顯示
            {
                if (speedRatioText != null) speedRatioText.text = "";
                if (frameSpeedText != null) frameSpeedText.text = "";
                return;
            }

            // 倍率：上游原位置（时钟上方）；低于 1x 时精确到 3 位小数（尾零自动省略）
            if (speedRatioText != null)
            {
                double ratio = EffectiveFrameRate() / 60.0;
                string ratioText = ratio < 1.0
                    ? System.Math.Round(ratio, 3).ToString("0.###")
                    : System.Math.Round(ratio, 2).ToString("0.#");
                speedRatioText.text = ratioText + "x";
            }

            // 帧速度：加速按钮下方
            if (frameSpeedText != null)
            {
                frameSpeedText.text = BulletTimePlugin.ShowFrameSpeedText.Value
                    ? FormatFrameRate(EffectiveFrameRate())
                    : "";
            }
        }

        public static void OnStoredGameTickChange()
        {
            if (infoTextGo != null)
            {
                infoText.text = GameStateManager.StoredGameTick.ToString();
            }
        }

        public static void OnPauseModeChange(bool pause)
        {
            if (infoTextGo != null)
            {
                timeTextGo.SetActive(!pause);
                infoTextGo.SetActive(pause);
                infoText.text = GameStateManager.StoredGameTick.ToString();

                if (sliderText != null)
                {
                    sliderText.text = pause ? "Pause".Translate() : $"{(int)slider.value}%";
                }
                SetSpeedRatioText();
            }

            SetHotkeyPauseMode(false); //當暫停模式有任何變化時取消熱鍵時停
        }

        private static void OnSliderChange(float value)
        {
            if (value == 0)
            {                
                GameStateManager.ManualPause = true; //滑條拉至0
                sliderText.text = "pause".Translate();
                if (!GameStateManager.Pause && NebulaCompat.IsMultiplayerActive)
                    NebulaCompat.SendPacket(PauseEvent.Pause);
            }
            else
            {
                GameStateManager.ManualPause = false;
                UpdateSliderText(value);
                if (GameStateManager.Pause && NebulaCompat.IsMultiplayerActive)
                {
                    NebulaCompat.SendPacket(PauseEvent.Resume);                    
                }
                ShowStatus("");
            }
            GameStateManager.SetSpeedRatio(value/100f);
            GameStateManager.FrameRateModeActive = false; // 拖动滑块即离开帧速率模式

            SetHotkeyPauseMode(false); //當滑條有任何變化時取消熱鍵時停
            SetSpeedRatioText(); // 右下角实际速度/帧速度随滑块实时更新
        }

        public static void SetHotkeyPauseMode(bool active)
        {
            GameStateManager.HotkeyPause = active;
            if (active)
            {
                if (NebulaCompat.IsMultiplayerActive && !NebulaCompat.IsClient)
                    NebulaCompat.SendPacket(PauseEvent.Pause);
                GameStateManager.PlayerPosition = GameMain.mainPlayer?.position ?? Vector3.zero;
                SkillSystem_Patch.Enable = GameStateManager.EnableMechaFunc;
                ShowStatus(BulletTimePlugin.StatusTextPause.Value);
            }
            else
            {
                SkillSystem_Patch.Enable = false;
            }
        }

        public static void OnKeyPause()
        {
            if (NebulaCompat.IsClient) //客戶端向主機提出暫停/恢復請求
            {
                if (!GameStateManager.Interactable) return; //鎖定狀態時無法送出請求

                if (!GameStateManager.Pause)
                {
                    NebulaCompat.SendPacket(PauseEvent.Pause);
                    NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.Pause);
                }
                else
                {
                    NebulaCompat.SendPacket(PauseEvent.Resume);
                    NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.Resume);
                }
                return;
            }

            if (GameStateManager.Pause == false) //不在時停狀態時,切換至熱鍵時停
            {
                if (UIRoot.instance.uiGame.autoSave.showTime == 0) // 不在自動存檔的動畫
                {
                    GameStateManager.ManualPause = true; //進入手動時停狀態
                    GameStateManager.SetPauseMode(true);
                    SetHotkeyPauseMode(true); //啟動熱鍵時停
                    if (NebulaCompat.IsMultiplayerActive) // 主機廣播暫停訊息
                        NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.Pause);
                }
            }
            else if (GameStateManager.Interactable) //如果不是在自動存檔中, 回歸暫停前的模式
            {
                if (GameStateManager.FrameRateModeActive)
                {
                    // 帧速率档暂停：精确回到 FrameRate 的帧速率（滑块 <1% 无法表达整数百分比）
                    GameStateManager.SetPauseMode(false);
                    GameStateManager.ManualPause = false;
                    GameStateManager.ApplyFrameRate(GameStateManager.LastFrameRate);
                    SyncSliderPosition();
                    ShowStatus(""); // 清除暂停状态提示（上游路径经 OnSliderChange 清除，此分支需显式清除）
                }
                else
                {
                    OnSliderChange(slider.value); // 回归滑块设定值
                }
                SetSpeedRatioText();
                if (NebulaCompat.IsMultiplayerActive) // 主機廣播恢復訊息
                    NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.Resume);
            }
        }

        public static void OnKeyStepOneFrame()
        {
            GameStateManager.StepOneFrame = true;
        }

        public static void OnKeySpeedUp()
        {
            // 直接复用现有的加速逻辑（mode=2）
            OnSpeedButtonClick(2);
        }

        public static void OnKeySpeedDown()
        {
            // 如果处于暂停状态，先恢复（与加速行为一致）
            if (GameStateManager.Pause)
            {
                OnKeyPause();
            }

            double currentUps = FPSController.instance.fixUPS;
            // 减速一档：减60，但不低于0（普通速度）
            double newUps = currentUps - 60.0;
            if (newUps < 0.0) newUps = 0.0;

            // 只有速度实际变化时才执行操作
            if ((currentUps - newUps) > 0.001)
            {
                FPSController.SetFixUPS(newUps);

                // 网络同步（参考加速逻辑，客户端用 SpeedDown，服务器用 SpeedSet）
                if (NebulaCompat.IsMultiplayerActive && NebulaCompat.SyncUps)
                {
                    if (NebulaCompat.IsClient)
                        NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.SpeedDown);
                    else
                        NebulaCompat.SendPlayerActionPacket(EPlayerSpeedAction.SpeedSet);
                }
            }
            // 更新速度显示
            SetSpeedRatioText();
        }

        // ---- 预设档位热键 ----

        // 切换任一非暂停档前，若处于暂停状态先解除（回归滑块设定值）
        private static void ExitPauseIfPaused()
        {
            if (!GameStateManager.Pause) return;
            if (slider != null && slider.value > 0f)
            {
                OnKeyPause(); // 正常路径：回归滑块设定值
            }
            else
            {
                // 滑块位于 0（帧速率 <0.6F/s 时等效百分比不足 1%，无法用整数滑块表达）：
                // 若仍走 OnKeyPause 会经 OnSliderChange(0) 再次暂停。改为直接解除时停，
                // 保持当前丢帧比例，随后由档位应用实际帧速率
                GameStateManager.SetPauseMode(false);
                GameStateManager.ManualPause = false;
            }
        }

        // 100% 速度档：滑块归位 100%，重置加速档，恢复标准 1x
        public static void OnKeyFullSpeed()
        {
            if (NebulaCompat.IsClient) return;
            if (!GameStateManager.Interactable) return;
            if (slider == null) return; // 主菜单中 UI 尚未创建
            ExitPauseIfPaused();
            // 记忆当前滑块值作为滑块减速模式（Ctrl+End 可恢复；100% 时保留原记忆）
            if (slider.value > 0f && slider.value < 100f)
            {
                GameStateManager.LastSliderSpeed = slider.value;
                if (BulletTimePlugin.SliderSpeed != null) BulletTimePlugin.SliderSpeed.Value = slider.value;
            }
            FPSController.SetFixUPS(0);
            GameStateManager.SetSpeedRatio(1f);
            GameStateManager.FrameRateModeActive = false;
            slider.SetValueWithoutNotify(100f);
            UpdateSliderText(100f); // 同步滑块文字（SetValueWithoutNotify 不触发 onValueChanged）
            SetSpeedRatioText();
        }

        // 帧速率档：恢复上次帧速率设定值（运行期记忆，初始取 cfg FrameRate）
        public static void OnKeyFrameRate()
        {
            if (NebulaCompat.IsClient) return;
            if (!GameStateManager.Interactable) return;
            if (slider == null) return; // 主菜单中 UI 尚未创建
            ExitPauseIfPaused();
            GameStateManager.ApplyFrameRate(GameStateManager.LastFrameRate);
            SyncSliderPosition();
            SetSpeedRatioText();
        }

        // 滑块减速模式：恢复记忆的滑块值（按 Ctrl+Home 时自动记忆，cfg SliderSpeed 跨存档保持）
        public static void OnKeySliderSpeed()
        {
            if (NebulaCompat.IsClient) return; // 客户端不可控制速度
            if (!GameStateManager.Interactable) return; // 自動存檔時停中不接受切換
            if (slider == null) return; // 主菜单中 UI 尚未创建
            ExitPauseIfPaused();
            FPSController.SetFixUPS(0); // 重置加速档
            float target = Mathf.Clamp(GameStateManager.LastSliderSpeed, 1f, 100f);
            if (slider.value != target)
            {
                slider.value = target; // 触发 onValueChanged -> OnSliderChange（同步速度与文字）
            }
            else
            {
                OnSliderChange(target); // 位置已一致时显式结算
            }
        }

        // 把滑块位置同步到帧速率档记忆值的等价百分比（不触发 OnSliderChange 重複結算）
        private static void SyncSliderPosition()
        {
            if (slider == null) return;
            slider.SetValueWithoutNotify(Mathf.Clamp((float)(GameStateManager.LastFrameRate / 60.0 * 100.0), 0f, 100f));
            UpdateSliderText(slider.value);
        }

        // 滑块位置经 SetValueWithoutNotify 变化时，手动同步滑块上的百分比文字
        private static void UpdateSliderText(float value)
        {
            if (sliderText != null) sliderText.text = $"{(int)value}%";
        }

        private static void OnAutosaveToggleChange(bool val)
        {
            BulletTimePlugin.EnableBackgroundAutosave.Value = val;
            GameSave_Patch.Enable(val);
            backgroundSaveToggle.isOn = val;
        }

        public static void ShowStatus(string message)
        {
            if (stateMessage == null)
            {
                GameObject go = GameObject.Find("UI Root/Overlay Canvas/In Game/Top Tips/Auto Save/content/tip-panel");
                GameObject statePanel = GameObject.Instantiate(go, go.transform.parent.parent);
                statePanel.transform.localPosition = new Vector3(-35, statePanel.transform.localPosition.y + BulletTimePlugin.StatusTextHeightOffset.Value, 0);
                GameObject.Destroy(statePanel.transform.Find("bg")?.gameObject);
                GameObject.Destroy(statePanel.transform.Find("icon")?.gameObject);
                GameObject.Destroy(statePanel.transform.Find("glow-1")?.gameObject);
                GameObject.Destroy(statePanel.transform.Find("achiev-ban-text")?.gameObject);
                stateMessage = statePanel.transform.Find("text").GetComponent<Text>();
            }
            stateMessage.transform.parent.gameObject.SetActive(message != "");
            stateMessage.text = message;
            CurrentStatus = message;
        }
    }
}
