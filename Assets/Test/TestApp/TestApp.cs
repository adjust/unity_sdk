#if (UNITY_ANDROID || UNITY_IOS)
using System;
using System.Net.Sockets;
#endif
using System.Collections;
using UnityEngine;
using AdjustSdk.Test;

public class TestApp : MonoBehaviour
{
    public static readonly string TAG = "[TestApp]";

#if UNITY_ANDROID
    private const string PLATFORM = "Android";
    private const string PORT = ":8443";
    private const string PROTOCOL = "https://";
    private const string IP = "192.168.21.190";
#elif UNITY_IOS
    private const string PLATFORM = "iOS";
    private const string PORT = ":8080";
    private const string PROTOCOL = "http://";
    private const string IP = "192.168.21.190";
    private TestLibraryiOS _testLibraryiOS;
#else
    private const string PLATFORM = "Unsupported";
    private const string PORT = ":8080";
    private const string PROTOCOL = "http://";
    private const string IP = "localhost";
#endif
    private const string OVERWRITE_URL = PROTOCOL + IP + PORT;
    private const string CONTROL_URL = "ws://" + IP + ":1987";

    IEnumerator Start()
    {
        // every element is drawn at a fixed position, so Unity can skip its layout pass
        useGUILayout = false;

#if (UNITY_ANDROID || UNITY_IOS)
        // The test session starts by itself as soon as the test server answers. On iOS the first
        // connection attempt makes the system ask for the "Local Network" permission, so the app
        // keeps trying until the connection goes through.
        bool isServerReachable = false;
        while (!isServerReachable)
        {
            TcpClient client = new TcpClient();
            IAsyncResult connecting = client.BeginConnect(IP, int.Parse(PORT.Substring(1)), null, null);
            float giveUpTime = Time.realtimeSinceStartup + 2;
            while (!connecting.IsCompleted && Time.realtimeSinceStartup < giveUpTime)
            {
                yield return null;
            }
            if (connecting.IsCompleted)
            {
                try
                {
                    client.EndConnect(connecting);
                    isServerReachable = true;
                }
                catch (Exception)
                {
                    // the server can't be reached yet
                }
            }
            client.Close();
            if (!isServerReachable)
            {
                yield return new WaitForSeconds(1);
            }
        }

        _status = "Test session is running";
        StartTestSession();
#else
        _status = "Tests can't run on this platform";
        yield break;
#endif
    }

    void OnDestroy()
    {
        ReleaseUi();
    }

    void OnGUI()
    {
        PrepareUi();

        float screenWidth = Screen.width;
        float screenHeight = Screen.height;
        float safeTop = screenHeight - Screen.safeArea.yMax;
        float safeBottom = Screen.safeArea.yMin;
        float barHeight = safeTop + Dp(56);

        GUI.DrawTexture(new Rect(0, 0, screenWidth, screenHeight), _backgroundTexture, ScaleMode.StretchToFill);
        Fill(new Rect(0, 0, screenWidth, barHeight), AdjustNavy);
        GUI.Label(new Rect(0, safeTop, screenWidth, Dp(56)), "Adjust Test App", _barTitleStyle);

        float width = Mathf.Min(screenWidth - Dp(48), Dp(560));
        float x = (screenWidth - width) / 2;
        float infoHeight = Dp(16 + 20 + 8 + 3 * 18 + 16);
        float height = Dp(80 + 32 + 36 + 8 + 24 + 40) + infoHeight;
        // the column sits in the middle of the space below the title bar
        float y = barHeight + Mathf.Max(Dp(24), (screenHeight - barHeight - safeBottom - height) / 2);

        // icon: a lab flask on a rounded tile
        Rect tile = new Rect(x + (width - Dp(80)) / 2, y, Dp(80), Dp(80));
        DrawShape(tile, _tileStyle, new Color(1, 1, 1, 0.1f));
        GUI.DrawTexture(new Rect(tile.x + Dp(20), tile.y + Dp(20), Dp(40), Dp(40)), _flaskTexture);
        y += Dp(80 + 32);

        GUI.Label(new Rect(x, y, width, Dp(36)), "Test Session", _titleStyle);
        y += Dp(36 + 8);

        GUI.Label(new Rect(x, y, width, Dp(24)), _status, _statusStyle);
        y += Dp(24 + 40);

        // connection info
        Rect info = new Rect(x, y, width, infoHeight);
        DrawShape(info, _infoStyle, new Color(1, 1, 1, 0.1f));
        DrawShape(info, _infoOutlineStyle, new Color(1, 1, 1, 0.2f));
        GUI.Label(new Rect(info.x + Dp(16), info.y + Dp(16), width - Dp(32), Dp(20)), "Connection Info", _infoTitleStyle);
        DrawInfoRow(info, 0, "Platform:", PLATFORM);
        DrawInfoRow(info, 1, "Test URL:", OVERWRITE_URL);
        DrawInfoRow(info, 2, "Control URL:", CONTROL_URL);
    }

    private void StartTestSession() 
    {
        ITestLibrary testLibrary = GetPlatformSpecificTestLibrary();
#if UNITY_IOS
        _testLibraryiOS = testLibrary as TestLibraryiOS;
#endif
        // Set specific tests to run.
        // testLibrary.AddTest("Test_ThirdPartySharing_after_install");
        // testLibrary.AddTestDirectory("purchase-verification");

        Log("Starting test session.");
        testLibrary.StartTestSession();
    }

    private ITestLibrary GetPlatformSpecificTestLibrary()
    {
#if UNITY_IOS
        return new TestLibraryiOS(OVERWRITE_URL, CONTROL_URL);
#elif UNITY_ANDROID
        return new TestLibraryAndroid(OVERWRITE_URL, CONTROL_URL);
#else
        Debug.Log("Cannot run integration tests (Error in TestApp.GetPlatformSpecificTestLibrary(...)). None of the supported platforms selected.");
        return null;
#endif
    }

#if UNITY_IOS
    public void ExecuteCommand(string commandJson)
    {
        _testLibraryiOS.ExecuteCommand(commandJson);
    }
#endif
    public static void Log(string message, bool useUnityDebug = false)
    {
#if UNITY_ANDROID
        var now = DateTime.Now;
        string currentTimeString = string.Format("{0}:{1}", now.ToShortTimeString(), now.Second);
        string output = string.Format("[{0}{1}]: {2}", currentTimeString, TAG, message);
        if (!useUnityDebug)
        {
            Console.WriteLine(output);
        }
        else
        {
            Debug.Log(output);
        }
#else
        Debug.Log(message);
#endif
    }

    public static void LogError(string message, bool useUnityDebug = false)
    {
#if UNITY_ANDROID
        var now = DateTime.Now;
        string currentTimeString = string.Format("{0}:{1}", now.ToShortTimeString(), now.Second);
        string output = string.Format("[{0}{1}][Error!]: {2}", currentTimeString, TAG, message);
        if (!useUnityDebug)
        {
            Console.WriteLine(output);
        }
        else
        {
            Debug.Log(output);
        }
#else
        Debug.LogError(message);
#endif
    }

    // -------------------------------------------------------------------------------------------
    // User interface. It is drawn with Unity's immediate mode GUI, so the test app needs no assets.
    // -------------------------------------------------------------------------------------------

    private static readonly Color AdjustNavy = new Color32(0x1B, 0x29, 0x51, 0xFF);
    private static readonly Color AdjustNavyLight = new Color32(0x2A, 0x3A, 0x5C, 0xFF);

    private string _status = "Connecting to the test server...";

    // screen pixels per design unit; the layout is made for a 400 units wide screen
    private float _scale;
    private Texture2D _whiteTexture;
    private Texture2D _backgroundTexture;
    private Texture2D _tileTexture;
    private Texture2D _infoTexture;
    private Texture2D _infoOutlineTexture;
    private Texture2D _flaskTexture;
    private GUIStyle _tileStyle;
    private GUIStyle _infoStyle;
    private GUIStyle _infoOutlineStyle;
    private GUIStyle _barTitleStyle;
    private GUIStyle _titleStyle;
    private GUIStyle _statusStyle;
    private GUIStyle _infoTitleStyle;
    private GUIStyle _infoLabelStyle;
    private GUIStyle _infoValueStyle;

    private float Dp(float units)
    {
        return Mathf.Round(units * _scale);
    }

    private void DrawInfoRow(Rect info, int row, string label, string value)
    {
        float y = info.y + Dp(16 + 20 + 8 + row * 18);
        GUI.Label(new Rect(info.x + Dp(16), y, Dp(80), Dp(18)), label, _infoLabelStyle);
        GUI.Label(new Rect(info.x + Dp(16 + 80), y, info.width - Dp(16 + 80 + 16), Dp(18)), value, _infoValueStyle);
    }

    private void Fill(Rect rect, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, _whiteTexture, ScaleMode.StretchToFill);
        GUI.color = previous;
    }

    private void DrawShape(Rect rect, GUIStyle shape, Color color)
    {
        if (Event.current.type != EventType.Repaint)
        {
            return;
        }
        Color previous = GUI.color;
        GUI.color = color;
        shape.Draw(rect, GUIContent.none, false, false, false, false);
        GUI.color = previous;
    }

    // textures and styles depend on the screen size, so they are made again when it changes
    private void PrepareUi()
    {
        float newScale = Mathf.Min(Screen.width, Screen.height) / 400f;
        if (_whiteTexture != null && Mathf.Approximately(newScale, _scale))
        {
            return;
        }
        ReleaseUi();
        _scale = newScale;

        _whiteTexture = MakeTexture(1, 1);
        _whiteTexture.SetPixel(0, 0, Color.white);
        _whiteTexture.Apply();

        // top to bottom gradient; the first row of a texture is its bottom one
        _backgroundTexture = MakeTexture(1, 64);
        for (int y = 0; y < 64; y++)
        {
            _backgroundTexture.SetPixel(0, y, Color.Lerp(AdjustNavyLight, AdjustNavy, y / 63f));
        }
        _backgroundTexture.Apply();

        int tileRadius = (int)Dp(16);
        int infoRadius = (int)Dp(12);
        _tileTexture = MakeRoundedTexture(tileRadius, 0);
        _infoTexture = MakeRoundedTexture(infoRadius, 0);
        _infoOutlineTexture = MakeRoundedTexture(infoRadius, Mathf.Max(1, Dp(1)));
        _flaskTexture = MakeIconTexture((int)Dp(40), new Vector2(0.38f, 0.10f), new Vector2(0.62f, 0.10f), new Vector2(0.62f, 0.40f),
            new Vector2(0.88f, 0.90f), new Vector2(0.12f, 0.90f), new Vector2(0.38f, 0.40f));

        _tileStyle = MakeShapeStyle(_tileTexture, tileRadius);
        _infoStyle = MakeShapeStyle(_infoTexture, infoRadius);
        _infoOutlineStyle = MakeShapeStyle(_infoOutlineTexture, infoRadius);

        _barTitleStyle = MakeTextStyle(20, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        _titleStyle = MakeTextStyle(28, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        _statusStyle = MakeTextStyle(16, FontStyle.Normal, new Color(1, 1, 1, 0.8f), TextAnchor.MiddleCenter);
        _infoTitleStyle = MakeTextStyle(14, FontStyle.Bold, new Color(1, 1, 1, 0.9f), TextAnchor.MiddleLeft);
        _infoLabelStyle = MakeTextStyle(12, FontStyle.Normal, new Color(1, 1, 1, 0.6f), TextAnchor.MiddleLeft);
        _infoValueStyle = MakeTextStyle(12, FontStyle.Normal, new Color(1, 1, 1, 0.8f), TextAnchor.MiddleLeft);
        _infoValueStyle.clipping = TextClipping.Clip;
    }

    private void ReleaseUi()
    {
        Destroy(_whiteTexture);
        Destroy(_backgroundTexture);
        Destroy(_tileTexture);
        Destroy(_infoTexture);
        Destroy(_infoOutlineTexture);
        Destroy(_flaskTexture);
        _whiteTexture = null;
    }

    private GUIStyle MakeTextStyle(float size, FontStyle fontStyle, Color color, TextAnchor alignment)
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = (int)Dp(size);
        style.fontStyle = fontStyle;
        style.alignment = alignment;
        style.normal.textColor = color;
        return style;
    }

    private GUIStyle MakeShapeStyle(Texture2D texture, int radius)
    {
        GUIStyle style = new GUIStyle();
        style.normal.background = texture;
        style.border = new RectOffset(radius, radius, radius, radius);
        return style;
    }

    private Texture2D MakeTexture(int width, int height)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.hideFlags = HideFlags.HideAndDontSave;
        return texture;
    }

    // A white square with round corners. Unity stretches only its middle part (see GUIStyle.border),
    // so one texture gives a crisp rounded rectangle of any size. With an outline width,
    // only the edge line of that width is filled.
    private Texture2D MakeRoundedTexture(int radius, float outline)
    {
        int size = radius * 2 + 2;
        Texture2D texture = MakeTexture(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // distance from the pixel to the centre of the nearest corner circle
                Vector2 pixel = new Vector2(x + 0.5f, y + 0.5f);
                Vector2 centre = new Vector2(Mathf.Clamp(pixel.x, radius, size - radius), Mathf.Clamp(pixel.y, radius, size - radius));
                float distance = Vector2.Distance(pixel, centre);
                float coverage = Mathf.Clamp01(radius - distance + 0.5f);
                if (outline > 0)
                {
                    coverage -= Mathf.Clamp01(radius - outline - distance + 0.5f);
                }
                texture.SetPixel(x, y, new Color(1, 1, 1, coverage));
            }
        }
        texture.Apply();
        return texture;
    }

    // A white shape on a transparent square. Corner points go from 0 to 1, with y pointing down.
    private Texture2D MakeIconTexture(int size, params Vector2[] corners)
    {
        const int samples = 4;
        Texture2D texture = MakeTexture(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // several sample points per pixel give smooth edges
                int inside = 0;
                for (int sampleY = 0; sampleY < samples; sampleY++)
                {
                    for (int sampleX = 0; sampleX < samples; sampleX++)
                    {
                        Vector2 point = new Vector2((x + (sampleX + 0.5f) / samples) / size, 1 - (y + (sampleY + 0.5f) / samples) / size);
                        if (IsInside(point, corners))
                        {
                            inside++;
                        }
                    }
                }
                texture.SetPixel(x, y, new Color(1, 1, 1, inside / (float)(samples * samples)));
            }
        }
        texture.Apply();
        return texture;
    }

    private static bool IsInside(Vector2 point, Vector2[] corners)
    {
        bool inside = false;
        for (int i = 0, j = corners.Length - 1; i < corners.Length; j = i++)
        {
            bool crosses = (corners[i].y > point.y) != (corners[j].y > point.y);
            if (crosses && point.x < (corners[j].x - corners[i].x) * (point.y - corners[i].y) / (corners[j].y - corners[i].y) + corners[i].x)
            {
                inside = !inside;
            }
        }
        return inside;
    }
}
