using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

using TMPro;

using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    #region singleton
    private static GameManager instance = null;
    public static GameManager Instance
    {
        get
        {
            if (null == instance)
            {
                Debug.LogError("Called too early");
            }
            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            DestroyImmediate(gameObject);
            return;
        }

        instance = this;
        Application.targetFrameRate = 120;

        GameSettings.file = Application.persistentDataPath + "/" + GameSettings.fileName + ".json";
        //immediately loads the settings file into memory
        gameSettings = GameSettings.Instance;
        input = InputManager.Instance;

        if (Input.GetJoystickNames().Length > 0 && !string.IsNullOrWhiteSpace(Input.GetJoystickNames()[0]))
        {
            input.controllerConnected = true;
        }

        SceneManager.sceneLoaded += FauxAwake;

        StartCoroutine(ICompareVersion());
        LoadSettings();

        DontDestroyOnLoad(gameObject);
    }
    #endregion

    private static readonly CultureInfo CultUS = new CultureInfo("en-US");

    private GameSettings gameSettings;
    private InputManager input;
    private TMP_Text updateNotice;
    private int selectedLink = -1;

    [NonSerialized] public List<Mapping> mappings = new List<Mapping>();
    [NonSerialized] public Dictionary<int, Sprite> spritesetImages = new Dictionary<int, Sprite>();
    [NonSerialized] public Dictionary<int, Sprite> backgroundImages = new Dictionary<int, Sprite>();
    [NonSerialized] public Animation currentAnimation = null;

    private void FauxAwake(Scene _s, LoadSceneMode _lsm)
    {
        Camera.main.backgroundColor = gameSettings.bgColor;

        if (gameSettings.firstLoad)
        {
            //Do initialization
            gameSettings.keyboardHotkeys = new GameSettings.Hotkeys[input.DefaultKeys.Count];
            int h = 0;
            foreach (KeyValuePair<InputManager.InputKey, KeyCode[]> Default in input.DefaultKeys)
            {
                InputManager.Key[] keys = input.Inputs[Default.Key].Where(x => x.type == InputManager.KeyType.Keyboard).ToArray();
                for (int i = 0; i < keys.Length; i++)
                {
                    keys[i].code = input.DefaultKeys[Default.Key][i];
                }

                gameSettings.keyboardHotkeys[h] = new GameSettings.Hotkeys() { nm = Default.Key, hks = Default.Value };
                h++;
            }

            foreach (KeyValuePair<InputManager.InputKey, KeyCode> Default in input.DefaultButtons)
            {
                InputManager.Key key = input.Inputs[Default.Key].FirstOrDefault(x => x.type == InputManager.KeyType.Controller);
                if (key != null)
                {
                    key.code = input.DefaultButtons[Default.Key];
                }
            }

            SaveInputs();
        }
    }

    private IEnumerator ICompareVersion()
    {
        UnityWebRequest www = UnityWebRequest.Get("https://github.com/Rorias/Raymanimator/releases/tag/V" + Application.version);
        yield return www.SendWebRequest();

        while (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
            yield return new WaitForSecondsRealtime(1);
            yield return ICompareVersion();
        }

        if (!www.downloadHandler.text.Contains("Latest"))
        {
            string updateText = " This is an older version of the Raymanimator.\n " +
                "Click <link=\"GithubID\"><font=\"FS Blue\">here</font></link> for the latest version.";
            Debug.Log(updateText);

            if (GameObject.Find("Update notice") != null)
            {
                updateNotice = GameObject.Find("Update notice").GetComponent<TMP_Text>();
                updateNotice.text = updateText;
            }
        }

        www.Dispose();
    }

    private void Update()
    {
        input.UpdateAxis();
    }

    private void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) || Input.GetKeyUp(KeyCode.Mouse0))
        {
            if (updateNotice == null)
            {
                return;
            }

            int linkIndex = TMP_TextUtilities.FindIntersectingLink(updateNotice, Input.mousePosition, null);

            // Clear previous link selection if one existed.
            if ((linkIndex == -1 && selectedLink != -1) || linkIndex != selectedLink)
            {
                selectedLink = -1;
            }

            // Handle new Link selection.
            if (linkIndex != -1 && linkIndex != selectedLink)
            {
                selectedLink = linkIndex;

                TMP_LinkInfo linkInfo = updateNotice.textInfo.linkInfo[linkIndex];

                Vector3 worldPointInRectangle;
                RectTransformUtility.ScreenPointToWorldPointInRectangle(updateNotice.rectTransform, Input.mousePosition, null, out worldPointInRectangle);

                switch (linkInfo.GetLinkID())
                {
                    case "GithubID":
                        Application.OpenURL("https://github.com/Rorias/Raymanimator/releases");
                        break;
                }
            }
        }
    }

    public void LoadSettings()
    {
        LoadMappings();
        LoadInputs();
    }

    private void LoadInputs()
    {
        input.LoadInputs(gameSettings);
    }

    public void SaveInputs()
    {
        input.SaveInputs(gameSettings);
        gameSettings.SaveSettings();
    }

    public void LoadMappings()
    {
        if (!Directory.Exists(Mapping.filePath))
        {
            DebugHelper.Log("The mapping folder has been destroyed or could not be found.", DebugHelper.Severity.error);
            return;
        }

        mappings.Clear();

        string[] fileMappings = Directory.GetFiles(Mapping.filePath, "*.json", SearchOption.AllDirectories);

        for (int i = 0; i < fileMappings.Length; i++)
        {
            Mapping m = Mapping.LoadMapping(Path.GetFileNameWithoutExtension(fileMappings[i]));
            mappings.Add(m);
        }
    }

    public void AddNewMapping(string _mappingName)
    {
        if (!Directory.Exists(Mapping.filePath))
        {
            DebugHelper.Log("The mapping folder has been destroyed or could not be found.", DebugHelper.Severity.error);
            return;
        }

        string[] fileMappings = Directory.GetFiles(Mapping.filePath, _mappingName + ".json", SearchOption.AllDirectories);
        Mapping m = Mapping.LoadMapping(Path.GetFileNameWithoutExtension(fileMappings[0]));
        mappings.Add(m);
    }

    public float ParseToSingle(string parseValue)
    {
        if (float.TryParse(parseValue, NumberStyles.Float, CultUS, out float conv))
        {
            return conv;
        }
        else
        {
            DebugHelper.Log("Could not parse empty value. Using 1.0 instead.", DebugHelper.Severity.error);
            return 1.0f;
        }
    }

    public string ParseToString(float parseValue)
    {
        return parseValue.ToString(CultUS);
    }
}
