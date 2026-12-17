

//  System
using System;
using System.IO;

// Unity
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

// Custom Datatypes
using Assets.Globals;
using TMPro;
using UnityEditor.Search;

public class UIText : MonoBehaviour
{
    /// <summary>
    /// Number of frames to average over
    /// </summary>
    [SerializeField] private uint averageDuration = 5;
    [SerializeField] private Text FPSTextElement;
    [SerializeField] private Text SpeedElement;
    [SerializeField] private Text PositionElement;
    [SerializeField] private bool debugLogging = false;
    [SerializeField] private TextMeshProUGUI WASDPrompt;
    [SerializeField] private GameObject promptBackground;
    [SerializeField] private GameObject PauseMenu;

    [SerializeField] private GameObject OptionsMenu;
    public GameObject GameOverScreen;

    public GameObject WinScreen;
    private Transform TopLeftCorner;
    [SerializeField] private Transform abovePlayer;
    private FunctionsInstance funcInst = new();
    private PlayerController movement;
    private float currFPS;
    private float roundedFPS;
    private string docPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    private string docName;
    private float deltaTime;
    private Vector3 playerVel;
    private Vector3 playerPos;
    private Vector3 smoothedPlayerVel;
    private Vector3[] prevPlayerVel1;
    private Vector3[] prevPlayerVel2;
    private VarTypes.Data data;
    private int screenWidth;
    private int screenHeight;
    private bool showDebugInfo;

    public bool showWinScreen;

    public bool showOptionsMenu;
    public bool showPauseMenu = false;
    private int wPressed;
    private int aPressed;
    private int sPressed;
    private int dPressed;
    private bool allKeysPressed = false;


    void Loginit_()
    {
        docPath += "\\FPS-Logs";
        docName = $"FPS-{DateTime.Now:dd-MM-yyyy_HH.mm.ss.fff}.csv";
        File.AppendAllText(Path.Combine(docPath, docName), $"Time,\tFPS\n");
    }
    void InitializeVars()
    {
        if (debugLogging) Loginit_();
        movement = GetComponent<PlayerController>();
        data = movement.data;
        playerVel = data.velocity;
        
        prevPlayerVel1 = new Vector3[averageDuration];
        prevPlayerVel2 = new Vector3[averageDuration + 1];
        showDebugInfo = false;
    }

    void ScreenInit()
    {
        screenWidth = Screen.width;
        screenHeight = Screen.height;
        TopLeftCorner = GetComponent<Transform>();
        float margin = 0.05f;
        // -screenWidth/2 and screenHeight/2 to align with the top-left corner
        // 0.95 for a 5% padding margin
        TopLeftCorner.localPosition = new Vector3(-(screenWidth / 2) * (1 - margin), ((1 - margin) * screenHeight/2) + screenHeight/2);
        abovePlayer.localPosition = new Vector3((float)(screenWidth/10), (float)(screenHeight/10));
    }

    void Start()
    {
        ScreenInit();
        InitializeVars();
        if (GameOverScreen == null)
        {
            Debug.LogWarning("GameOverScreen is not assigned in the inspector.");
            GameOverScreen = new GameObject("GameOverScreen", typeof(GameOver));
            GameOverScreen.SetActive(false);
        }
        GameOverScreen.gameObject.SetActive(false);
        WinScreen.gameObject.SetActive(false);

        
    }

    // Update is called once per frame
    public void Update()
    {
        HandleInputs();
        allKeysPressed = wPressed * aPressed * sPressed * dPressed != 0;

        WASDPrompt.gameObject.SetActive(!allKeysPressed);
        promptBackground.SetActive(!allKeysPressed);

        if (!showDebugInfo)
        {
            PositionElement.gameObject.SetActive(false);
            FPSTextElement.gameObject.SetActive(false);
            SpeedElement.gameObject.SetActive(false);
        }
        else
        {
            PositionElement.gameObject.SetActive(true);
            FPSTextElement.gameObject.SetActive(true);
            SpeedElement.gameObject.SetActive(true);
        }

        if (!showPauseMenu)
        {
            PauseMenu.SetActive(false);
        }
        else
        {
            PauseMenu.SetActive(true);
        }

        if (showWinScreen)
        {
            WinScreen.SetActive(true);
        }
        else
        {
            WinScreen.SetActive(false);
        }

        if (showOptionsMenu) 
        {
            OptionsMenu.SetActive(true);
        } 
        else 
        {
            OptionsMenu.SetActive(false);
        }

        data = movement.data;
        playerVel = data.velocity;
        playerPos = data.position;
        deltaTime = Time.deltaTime;

        prevPlayerVel1 = prevPlayerVel2[0..(int)averageDuration];
        prevPlayerVel2[0] = playerVel;

        for(int i = 0; i < averageDuration; i++)
        {
            prevPlayerVel2[i + 1] = prevPlayerVel1[i];
        }

        smoothedPlayerVel = funcInst.AverageOverFrames(prevPlayerVel2, (int)averageDuration);
        smoothedPlayerVel = funcInst.Round(smoothedPlayerVel, 2);
        
        roundedFPS = funcInst.Round(currFPS, 1);
        playerPos = funcInst.Round(playerPos, 1) * 10;


        FPS();
        if (debugLogging) FPSFileWrite();
        SetText(FPSTextElement,$"{roundedFPS}fps");
        SetText(SpeedElement, $"{smoothedPlayerVel.x}, {smoothedPlayerVel.y}");
        SetText(PositionElement, $"X: {playerPos.x} Y: {playerPos.y}\nT: {funcInst.Round(Time.timeAsDouble,2)} sec");
	}

    void HandleInputs()
    {
        if (Keyboard.current.rKey.isPressed)
        {
            ScreenInit();
        }

        if (Keyboard.current.altKey.wasPressedThisFrame)
        {
            showDebugInfo = !showDebugInfo;
        }
        if (Keyboard.current.wKey.wasPressedThisFrame) wPressed = 1;
        if (Keyboard.current.aKey.wasPressedThisFrame) aPressed = 1;
        if (Keyboard.current.sKey.wasPressedThisFrame) sPressed = 1;
        if (Keyboard.current.dKey.wasPressedThisFrame) dPressed = 1;
        if (Keyboard.current.escapeKey.wasPressedThisFrame) showPauseMenu = !showPauseMenu;
    }

    void SetText(Text textElement, string text)
    {
        textElement.text = text;
    }

    void FPS()
    {
        currFPS = GlobalVars.framesPerSecond;
    }

    void FPSFileWrite()
    {
        File.AppendAllText(Path.Combine(docPath, docName), $"{Time.time},\t{currFPS}\n");
    }

    public void GameOver()
    {
        GameOverScreen.SetActive( true );
    }
}