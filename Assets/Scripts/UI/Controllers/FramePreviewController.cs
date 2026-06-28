using System;
using System.Collections;
using System.Collections.Generic;

using TMPro;

using UnityEngine;
using UnityEngine.UI;

public class FramePreviewController : MonoBehaviour
{
    private bool multiSelect = false;
    public Camera mainCam;
    public Camera thumbCam;
    public Transform framePreviewHolder;
    public GameObject prefabFramePreview;

    private List<GameObject> framePreviews = new List<GameObject>();
    private List<GameObject> selectedFrames = new List<GameObject>();

    private Slider frameSelectSlider;

    private InputManager input;

    private int previousSelectedFrame;

    private void Start()
    {
        input = InputManager.Instance;
    }

    public void GenerateInitialFramePreviews(Slider _frameSelectSlider, Animation _thisAnim)
    {
        frameSelectSlider = _frameSelectSlider;
        mainCam.gameObject.SetActive(false);
        thumbCam.gameObject.SetActive(true);
        for (int frame = 0; frame < _thisAnim.frames.Count; frame++)
        {
            frameSelectSlider.value = frame;
            GenerateFramePreview(frame);
        }

        thumbCam.gameObject.SetActive(false);
        mainCam.gameObject.SetActive(true);
    }

    public void GenerateFramePreview(int _frame)
    {
        RenderTexture screenTexture = new RenderTexture(Screen.width, Screen.height, 16);
        thumbCam.targetTexture = screenTexture;
        RenderTexture.active = screenTexture;
        thumbCam.Render();

        Texture2D renderedTexture = new Texture2D(Screen.width, Screen.height, TextureFormat.RGBA32, false);
        renderedTexture.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        renderedTexture.Apply();

        RenderTexture.active = null;
        thumbCam.targetTexture = null;

        Sprite previewThumbnail = Sprite.Create(renderedTexture, new Rect(0, 0, renderedTexture.width, renderedTexture.height), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
        GameObject framePreview = Instantiate(prefabFramePreview, framePreviewHolder);
        framePreview.transform.GetComponent<Image>().sprite = previewThumbnail;
        framePreview.transform.GetChild(0).GetComponent<Image>().color = Color.red;
        framePreview.transform.GetChild(1).GetComponent<TMP_Text>().text = (_frame + 1).ToString();
        framePreview.name = "FramePreview" + _frame;
        framePreviews.Add(framePreview);
    }

    private void Update()
    {
        if (input.GetKeyDown(InputManager.InputKey.MultiSelect))
        {
            multiSelect = true;
        }

        if (input.GetKeyUp(InputManager.InputKey.MultiSelect))
        {
            multiSelect = false;
        }

        if (Input.GetKeyUp(KeyCode.Mouse0) && !multiSelect)
        {
            UIUtility.GetRayResults();
            //If something was clicked, keep the menu open
            if (UIUtility.rayResults.Count > 0)
            {
                if (UIUtility.rayResults[0].gameObject.name.StartsWith("FramePreview"))
                {
                    DeselectFrame(previousSelectedFrame);
                    int frame = Convert.ToInt32(UIUtility.rayResults[0].gameObject.name.Substring(12));
                    SelectFrame(frame);
                    previousSelectedFrame = frame;
                }
            }
        }
    }

    private void SelectFrame(int _frame)
    {
        frameSelectSlider.value = _frame;
        framePreviews[_frame].transform.GetComponent<Image>().color = Color.white;
        framePreviews[_frame].transform.GetChild(0).GetComponent<Image>().color = Color.blue;
        selectedFrames.Add(framePreviews[_frame]);
    }

    private void DeselectFrame(int _frame)
    {
        framePreviews[_frame].transform.GetComponent<Image>().color = new Color(1, 1, 1, 0.75f);
        framePreviews[_frame].transform.GetChild(0).GetComponent<Image>().color = Color.red;
        selectedFrames.Remove(framePreviews[_frame]);
    }
}
