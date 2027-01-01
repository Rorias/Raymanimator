using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using TMPro;

using UnityEngine;
using UnityEngine.UI;

public class ResolutionSetting : Settings
{
    public Toggle fullscreenToggle;
    public TMP_DropdownPlus resolutionDD;

    private Dictionary<int, string> resOptions = new Dictionary<int, string>();
    private Dictionary<int, int> resTranslation = new Dictionary<int, int>();

    protected override void Awake()
    {
        base.Awake();

        resolutionDD.onValueChanged.AddListener(delegate { SetResolution(); });
        fullscreenToggle.onValueChanged.AddListener((_state) => StartCoroutine(ISetFullscreen(_state)));
    }

    private void Start()
    {
        LoadFullscreenSettings();
        LoadResSettings();
    }

    public void LoadFullscreenSettings()
    {
        fullscreenToggle.isOn = settings.fullScreen;
    }

    public IEnumerator ISetFullscreen(bool _state)
    {
        Screen.fullScreenMode = _state ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        settings.fullScreen = _state;
        yield return null;
        SetResolution();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            Debug.Log(Screen.fullScreenMode);
        }
    }

    public void LoadResSettings()
    {
        resolutionDD.ClearOptions();

        resOptions = CreateResolutions();
        resolutionDD.AddOptions(resOptions.Values.ToList());

        foreach (KeyValuePair<int, string> kvp in resOptions)
        {
            resolutionDD.options[kvp.Key].text = kvp.Value;
        }

        int option = settings.resNumber;
        if (settings.resNumber == -1)
        {
            option = resOptions.FirstOrDefault(x => x.Value.StartsWith(Screen.currentResolution.width.ToString()) && x.Value.EndsWith(Screen.currentResolution.refreshRateRatio.ToString())).Key;
        }

        resolutionDD.value = option;
    }

    public void SetResolution()
    {
        settings.resNumber = resolutionDD.value;

        foreach (KeyValuePair<int, string> kvp in resOptions)
        {
            if (kvp.Key == settings.resNumber)
            {
                Resolution res = Screen.resolutions[resTranslation[kvp.Key]];
                Debug.Log(res);
                Screen.SetResolution(res.width, res.height, Screen.fullScreenMode, res.refreshRateRatio);
                break;
            }
        }

        settings.SaveSettings();
    }

    private Dictionary<int, string> CreateResolutions()
    {
        Dictionary<int, string> resOptions = new Dictionary<int, string>();

        Resolution[] resolutions = Screen.resolutions;

        Debug.Log("Fullscreen res: " + Display.main.systemWidth + " width, " + Display.main.systemHeight + " height");

        int gcd = GetGCD();

        float fullScreenRatio = (float)Display.main.systemWidth / (float)Display.main.systemHeight;
        int fullScreenWidthRatio = Display.main.systemWidth / gcd;
        int fullScreenHeightRatio = Display.main.systemHeight / gcd;

        Debug.Log("Fullscreen ratios: " + fullScreenRatio + " ratio, " + fullScreenWidthRatio + " width, " + fullScreenHeightRatio + " height");

        int resIndex = 0;
        for (int i = 0; i < resolutions.Length; i++)
        {
            bool nativeResolution = resolutions[i].height % fullScreenHeightRatio == 0 && resolutions[i].width % fullScreenWidthRatio == 0 &&
                Mathf.Approximately((float)resolutions[i].width / (float)resolutions[i].height, fullScreenRatio);
            bool fhdResolution = resolutions[i].height % 9 == 0 && resolutions[i].width % 16 == 0 &&
                Mathf.Approximately((float)resolutions[i].width / (float)resolutions[i].height, 1.777778f);
            bool goldenResolution = resolutions[i].height % 10 == 0 && resolutions[i].width % 16 == 0 &&
                Mathf.Approximately((float)resolutions[i].width / (float)resolutions[i].height, 1.6f);
            if (nativeResolution || fhdResolution || goldenResolution)
            {
                resTranslation.Add(resIndex, i);
                resOptions.Add(resIndex, resolutions[i].width + "x" + resolutions[i].height + " : " + resolutions[i].refreshRateRatio.value);
                resIndex++;
            }
        }

        return resOptions;
    }

    private int GetGCD()
    {
        int biggest = Display.main.systemWidth > Display.main.systemHeight ? Display.main.systemWidth : Display.main.systemHeight;
        int smallest = Display.main.systemWidth > Display.main.systemHeight ? Display.main.systemHeight : Display.main.systemWidth;
        int remainder = biggest % smallest;
        while (remainder > 0)
        {
            biggest = smallest;
            smallest = remainder;
            remainder = biggest % smallest;
        }

        return smallest;
    }
}
