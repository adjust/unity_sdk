using System;
using System.Text;
using UnityEngine;
using AdjustSdk;

public class Example : MonoBehaviour
{
    private const string AppToken = "2fm9gkqubvpc";
    private const string EventTokenSimple = "g3mfiw";
    private const string EventTokenRevenue = "a4fd35";
    private const string EventTokenCallback = "34vgg9";
    private const string EventTokenPartner = "w788qs";

    private bool isSdkEnabled = true;
    private bool isOfflineModeOn = false;

    void Start()
    {
        // every element is drawn at a fixed position, so Unity can skip its layout pass
        useGUILayout = false;

        AdjustConfig adjustConfig = new AdjustConfig(AppToken, AdjustEnvironment.Sandbox);
        adjustConfig.LogLevel = AdjustLogLevel.Verbose;
        adjustConfig.AttributionChangedDelegate = AttributionChangedCallback;
        adjustConfig.EventSuccessDelegate = EventSuccessCallback;
        adjustConfig.EventFailureDelegate = EventFailureCallback;
        adjustConfig.SessionSuccessDelegate = SessionSuccessCallback;
        adjustConfig.SessionFailureDelegate = SessionFailureCallback;
        adjustConfig.DeferredDeeplinkDelegate = DeferredDeeplinkCallback;
        Adjust.InitSdk(adjustConfig);

        Adjust.IsEnabled(enabled => isSdkEnabled = enabled);
    }

    void OnDestroy()
    {
        ReleaseUi();
    }

    void OnGUI()
    {
        PrepareUi();
        HandleScrolling();

        float screenWidth = Screen.width;
        float screenHeight = Screen.height;
        float safeTop = screenHeight - Screen.safeArea.yMax;
        float safeBottom = Screen.safeArea.yMin;
        float barHeight = safeTop + Dp(56);

        GUI.DrawTexture(new Rect(0, 0, screenWidth, screenHeight), backgroundTexture, ScaleMode.StretchToFill);

        // everything below the title bar scrolls
        viewHeight = screenHeight - barHeight;
        GUI.BeginClip(new Rect(0, barHeight, screenWidth, viewHeight));
        columnWidth = Mathf.Min(screenWidth - Dp(40), Dp(560));
        columnX = (screenWidth - columnWidth) / 2;
        columnY = Dp(20) - scrollOffset;

        DrawIntro();

        DrawSectionTitle("Event Tracking");
        if (DrawButton("Track Simple Event"))
        {
            TrackSimpleEvent();
        }
        if (DrawButton("Track Revenue Event"))
        {
            TrackRevenueEvent();
        }
        if (DrawButton("Track Callback Event"))
        {
            TrackCallbackEvent();
        }
        if (DrawButton("Track Partner Event"))
        {
            TrackPartnerEvent();
        }

        DrawSectionTitle("Device Information");
#if UNITY_ANDROID
        if (DrawButton("Get Google AdId"))
        {
            GetGoogleAdId();
        }
#elif UNITY_IOS
        if (DrawButton("Get IDFA"))
        {
            GetIdfa();
        }
#endif
        if (DrawButton("Get Adjust Identifier"))
        {
            GetAdjustIdentifier();
        }
        if (DrawButton("Get Attribution"))
        {
            GetAttribution();
        }

        DrawSectionTitle("SDK Control");
        if (DrawButton(isSdkEnabled ? "Disable SDK" : "Enable SDK"))
        {
            ToggleSdkState();
        }
        if (DrawButton(isOfflineModeOn ? "Turn Offline Mode OFF" : "Turn Offline Mode ON"))
        {
            ToggleOfflineMode();
        }
        if (DrawButton("Is Enabled?"))
        {
            CheckIfSdkEnabled();
        }

        contentHeight = columnY + scrollOffset + Dp(8) + safeBottom;
        GUI.EndClip();

        // title bar
        Fill(new Rect(0, 0, screenWidth, barHeight), AdjustNavy);
        GUI.Label(new Rect(0, safeTop, screenWidth, Dp(56)), "Adjust Example", barTitleStyle);

        if (dialogTitle != null)
        {
            DrawDialog();
        }
    }

    private void TrackSimpleEvent()
    {
        AdjustEvent adjustEvent = new AdjustEvent(EventTokenSimple);
        Adjust.TrackEvent(adjustEvent);
    }

    private void TrackRevenueEvent()
    {
        AdjustEvent adjustEvent = new AdjustEvent(EventTokenRevenue);
        adjustEvent.SetRevenue(0.25, "EUR");
        Adjust.TrackEvent(adjustEvent);
    }

    private void TrackCallbackEvent()
    {
        AdjustEvent adjustEvent = new AdjustEvent(EventTokenCallback);
        adjustEvent.AddCallbackParameter("key", "value");
        adjustEvent.AddCallbackParameter("foo", "bar");
        Adjust.TrackEvent(adjustEvent);
    }

    private void TrackPartnerEvent()
    {
        AdjustEvent adjustEvent = new AdjustEvent(EventTokenPartner);
        adjustEvent.AddPartnerParameter("key", "value");
        adjustEvent.AddPartnerParameter("foo", "bar");
        Adjust.TrackEvent(adjustEvent);
    }

    private void GetGoogleAdId()
    {
        Adjust.GetGoogleAdId(googleAdId =>
        {
            ShowDialog("Google Advertising ID", "Received Google Advertising ID:\n" + googleAdId);
        });
    }

    private void GetIdfa()
    {
        Adjust.GetIdfa(idfa =>
        {
            ShowDialog("IDFA", "Received IDFA:\n" + idfa);
        });
    }

    private void GetAdjustIdentifier()
    {
        Adjust.GetAdid(adid =>
        {
            ShowDialog("Adjust Identifier", "Received Adjust identifier:\n" + adid);
        });
    }

    private void GetAttribution()
    {
        Adjust.GetAttribution(attribution =>
        {
            StringBuilder info = new StringBuilder("Attribution data:\n\n");
            AppendField(info, "Tracker token", attribution.TrackerToken);
            AppendField(info, "Tracker name", attribution.TrackerName);
            AppendField(info, "Campaign", attribution.Campaign);
            AppendField(info, "Network", attribution.Network);
            AppendField(info, "Creative", attribution.Creative);
            AppendField(info, "Adgroup", attribution.Adgroup);
            AppendField(info, "Click label", attribution.ClickLabel);
            AppendField(info, "Cost type", attribution.CostType);
            AppendField(info, "Cost amount", attribution.CostAmount);
            AppendField(info, "Cost currency", attribution.CostCurrency);
            AppendField(info, "FB install referrer", attribution.FbInstallReferrer);
            ShowDialog("Attribution", info.ToString().TrimEnd());
        });
    }

    private void AppendField(StringBuilder info, string name, object value)
    {
        if (value != null)
        {
            info.Append(name).Append(": ").Append(value).Append("\n");
        }
    }

    private void ToggleSdkState()
    {
        Adjust.IsEnabled(enabled =>
        {
            if (enabled)
            {
                Adjust.Disable();
                ShowDialog("SDK State", "Adjust SDK has been disabled");
            }
            else
            {
                Adjust.Enable();
                ShowDialog("SDK State", "Adjust SDK has been enabled");
            }
            isSdkEnabled = !enabled;
        });
    }

    private void ToggleOfflineMode()
    {
        if (isOfflineModeOn)
        {
            Adjust.SwitchBackToOnlineMode();
        }
        else
        {
            Adjust.SwitchToOfflineMode();
        }
        isOfflineModeOn = !isOfflineModeOn;
    }

    private void CheckIfSdkEnabled()
    {
        Adjust.IsEnabled(enabled =>
        {
            ShowDialog("SDK Enabled?", "Adjust SDK is enabled = " + enabled);
        });
    }

    public void AttributionChangedCallback(AdjustAttribution attributionData)
    {
        Debug.Log("Attribution changed!");

        if (attributionData.TrackerName != null)
        {
            Debug.Log("Tracker name: " + attributionData.TrackerName);
        }
        if (attributionData.TrackerToken != null)
        {
            Debug.Log("Tracker token: " + attributionData.TrackerToken);
        }
        if (attributionData.Network != null)
        {
            Debug.Log("Network: " + attributionData.Network);
        }
        if (attributionData.Campaign != null)
        {
            Debug.Log("Campaign: " + attributionData.Campaign);
        }
        if (attributionData.Adgroup != null)
        {
            Debug.Log("Adgroup: " + attributionData.Adgroup);
        }
        if (attributionData.Creative != null)
        {
            Debug.Log("Creative: " + attributionData.Creative);
        }
        if (attributionData.ClickLabel != null)
        {
            Debug.Log("Click label: " + attributionData.ClickLabel);
        }
        if (attributionData.JsonResponse != null)
        {
            Debug.Log("JsonResponse: " + attributionData.GetJsonResponseAsString());
        }
    }

    public void EventSuccessCallback(AdjustEventSuccess eventSuccessData)
    {
        Debug.Log("Event tracked successfully!");

        if (eventSuccessData.Message != null)
        {
            Debug.Log("Message: " + eventSuccessData.Message);
        }
        if (eventSuccessData.Timestamp != null)
        {
            Debug.Log("Timestamp: " + eventSuccessData.Timestamp);
        }
        if (eventSuccessData.Adid != null)
        {
            Debug.Log("Adid: " + eventSuccessData.Adid);
        }
        if (eventSuccessData.EventToken != null)
        {
            Debug.Log("EventToken: " + eventSuccessData.EventToken);
        }
        if (eventSuccessData.CallbackId != null)
        {
            Debug.Log("CallbackId: " + eventSuccessData.CallbackId);
        }
        if (eventSuccessData.JsonResponse != null)
        {
            Debug.Log("JsonResponse: " + eventSuccessData.GetJsonResponseAsString());
        }
    }

    public void EventFailureCallback(AdjustEventFailure eventFailureData)
    {
        Debug.Log("Event tracking failed!");

        if (eventFailureData.Message != null)
        {
            Debug.Log("Message: " + eventFailureData.Message);
        }
        if (eventFailureData.Timestamp != null)
        {
            Debug.Log("Timestamp: " + eventFailureData.Timestamp);
        }
        if (eventFailureData.Adid != null)
        {
            Debug.Log("Adid: " + eventFailureData.Adid);
        }
        if (eventFailureData.EventToken != null)
        {
            Debug.Log("EventToken: " + eventFailureData.EventToken);
        }
        if (eventFailureData.CallbackId != null)
        {
            Debug.Log("CallbackId: " + eventFailureData.CallbackId);
        }
        if (eventFailureData.JsonResponse != null)
        {
            Debug.Log("JsonResponse: " + eventFailureData.GetJsonResponseAsString());
        }

        Debug.Log("WillRetry: " + eventFailureData.WillRetry.ToString());
    }

    public void SessionSuccessCallback(AdjustSessionSuccess sessionSuccessData)
    {
        Debug.Log("Session tracked successfully!");

        if (sessionSuccessData.Message != null)
        {
            Debug.Log("Message: " + sessionSuccessData.Message);
        }
        if (sessionSuccessData.Timestamp != null)
        {
            Debug.Log("Timestamp: " + sessionSuccessData.Timestamp);
        }
        if (sessionSuccessData.Adid != null)
        {
            Debug.Log("Adid: " + sessionSuccessData.Adid);
        }
        if (sessionSuccessData.JsonResponse != null)
        {
            Debug.Log("JsonResponse: " + sessionSuccessData.GetJsonResponseAsString());
        }
    }

    public void SessionFailureCallback(AdjustSessionFailure sessionFailureData)
    {
        Debug.Log("Session tracking failed!");

        if (sessionFailureData.Message != null)
        {
            Debug.Log("Message: " + sessionFailureData.Message);
        }
        if (sessionFailureData.Timestamp != null)
        {
            Debug.Log("Timestamp: " + sessionFailureData.Timestamp);
        }
        if (sessionFailureData.Adid != null)
        {
            Debug.Log("Adid: " + sessionFailureData.Adid);
        }
        if (sessionFailureData.JsonResponse != null)
        {
            Debug.Log("JsonResponse: " + sessionFailureData.GetJsonResponseAsString());
        }

        Debug.Log("WillRetry: " + sessionFailureData.WillRetry.ToString());
    }

    private void DeferredDeeplinkCallback(string deeplinkURL)
    {
        Debug.Log("Deferred deeplink reported!");

        if (deeplinkURL != null)
        {
            Debug.Log("Deeplink URL: " + deeplinkURL);
        }
        else
        {
            Debug.Log("Deeplink URL is null!");
        }
    }

    // ------------------------------------------------------------------------------------------
    // User interface. It is drawn with Unity's immediate mode GUI, so the example needs no assets.
    // ------------------------------------------------------------------------------------------

    private static readonly Color AdjustNavy = new Color32(0x1B, 0x29, 0x51, 0xFF);
    private static readonly Color AdjustNavyLight = new Color32(0x2A, 0x3A, 0x5C, 0xFF);

    // screen pixels per design unit; the layout below is made for a 400 units wide screen
    private float scale;
    private Texture2D whiteTexture;
    private Texture2D backgroundTexture;
    private Texture2D buttonTexture;
    private Texture2D buttonPressedTexture;
    private Texture2D cardTexture;
    private GUIStyle buttonStyle;
    private GUIStyle buttonShapeStyle;
    private GUIStyle cardStyle;
    private GUIStyle barTitleStyle;
    private GUIStyle titleStyle;
    private GUIStyle descriptionStyle;
    private GUIStyle sectionTitleStyle;
    private GUIStyle dialogTitleStyle;
    private GUIStyle dialogMessageStyle;
    private GUIStyle dialogButtonStyle;

    // where the next element of the scrolling column goes
    private float columnX;
    private float columnY;
    private float columnWidth;

    private float scrollOffset;
    private float contentHeight;
    private float viewHeight;
    private Vector2 touchStart;
    private bool isScrolling;

    // the dialog is on screen while it has a title
    private string dialogTitle;
    private string dialogMessage;

    private void ShowDialog(string title, string message)
    {
        Debug.Log("[AdjustExample]: " + title + " - " + message);
        dialogTitle = title;
        dialogMessage = message;
    }

    private float Dp(float units)
    {
        return Mathf.Round(units * scale);
    }

    private void DrawIntro()
    {
        // icon: three bars on a rounded tile
        Rect tile = new Rect(columnX + (columnWidth - Dp(80)) / 2, columnY, Dp(80), Dp(80));
        DrawShape(tile, cardStyle, new Color(1, 1, 1, 0.1f));
        float[] barHeights = { 16, 28, 40 };
        for (int i = 0; i < barHeights.Length; i++)
        {
            Fill(new Rect(tile.x + Dp(20 + i * 16), tile.y + Dp(60 - barHeights[i]), Dp(8), Dp(barHeights[i])), Color.white);
        }
        columnY += Dp(80 + 16);

        GUI.Label(new Rect(columnX, columnY, columnWidth, Dp(36)), "Adjust SDK Demo", titleStyle);
        columnY += Dp(36 + 8);

        GUIContent description = new GUIContent("Explore the full functionality of the Adjust SDK\nwith this example application");
        float descriptionHeight = descriptionStyle.CalcHeight(description, columnWidth);
        GUI.Label(new Rect(columnX, columnY, columnWidth, descriptionHeight), description, descriptionStyle);
        columnY += descriptionHeight + Dp(12);
    }

    private void DrawSectionTitle(string title)
    {
        columnY += Dp(20);
        GUI.Label(new Rect(columnX, columnY, columnWidth, Dp(28)), title, sectionTitleStyle);
        columnY += Dp(28 + 16);
    }

    private bool DrawButton(string text)
    {
        Rect rect = new Rect(columnX, columnY, columnWidth, Dp(56));
        columnY += Dp(56 + 12);

        DrawShape(new Rect(rect.x, rect.y + Dp(3), rect.width, rect.height), buttonShapeStyle, new Color(0, 0, 0, 0.2f));
        if (dialogTitle != null)
        {
            // a dialog is open: the button is only drawn, touches belong to the dialog
            if (Event.current.type == EventType.Repaint)
            {
                buttonStyle.Draw(rect, text, false, false, false, false);
            }
            return false;
        }
        return GUI.Button(rect, text, buttonStyle);
    }

    private void DrawDialog()
    {
        float screenWidth = Screen.width;
        float screenHeight = Screen.height;
        Fill(new Rect(0, 0, screenWidth, screenHeight), new Color(0, 0, 0, 0.5f));

        float width = Mathf.Min(screenWidth - Dp(64), Dp(400));
        float textWidth = width - Dp(48);
        float titleHeight = dialogTitleStyle.CalcHeight(new GUIContent(dialogTitle), textWidth);
        // a very long message is cut off at the bottom
        float messageHeight = Mathf.Min(dialogMessageStyle.CalcHeight(new GUIContent(dialogMessage), textWidth), screenHeight - Dp(280));
        float height = Dp(24) + titleHeight + Dp(16) + messageHeight + Dp(8 + 40 + 8);

        Rect card = new Rect((screenWidth - width) / 2, (screenHeight - height) / 2, width, height);
        DrawShape(card, cardStyle, Color.white);
        GUI.Label(new Rect(card.x + Dp(24), card.y + Dp(24), textWidth, titleHeight), dialogTitle, dialogTitleStyle);
        GUI.Label(new Rect(card.x + Dp(24), card.y + Dp(24) + titleHeight + Dp(16), textWidth, messageHeight), dialogMessage, dialogMessageStyle);
        if (GUI.Button(new Rect(card.xMax - Dp(16 + 64), card.yMax - Dp(8 + 40), Dp(64), Dp(40)), "OK", dialogButtonStyle))
        {
            dialogTitle = null;
        }
    }

    private void HandleScrolling()
    {
        Event current = Event.current;
        if (dialogTitle == null)
        {
            if (current.type == EventType.MouseDown)
            {
                touchStart = current.mousePosition;
                isScrolling = false;
            }
            else if (current.type == EventType.MouseDrag)
            {
                if (!isScrolling && Mathf.Abs(current.mousePosition.y - touchStart.y) > Dp(8))
                {
                    // the finger moved far enough to mean scrolling, so the button under it must not fire
                    isScrolling = true;
                    GUIUtility.hotControl = 0;
                }
                if (isScrolling)
                {
                    scrollOffset -= current.delta.y;
                    current.Use();
                }
            }
            else if (current.type == EventType.ScrollWheel)
            {
                scrollOffset += current.delta.y * Dp(16);
                current.Use();
            }
        }
        scrollOffset = Mathf.Clamp(scrollOffset, 0, Mathf.Max(0, contentHeight - viewHeight));
    }

    private void Fill(Rect rect, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, whiteTexture, ScaleMode.StretchToFill);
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
        if (whiteTexture != null && Mathf.Approximately(newScale, scale))
        {
            return;
        }
        ReleaseUi();
        scale = newScale;

        whiteTexture = MakeTexture(1, 1);
        whiteTexture.SetPixel(0, 0, Color.white);
        whiteTexture.Apply();

        // top to bottom gradient; the first row of a texture is its bottom one
        backgroundTexture = MakeTexture(1, 64);
        for (int y = 0; y < 64; y++)
        {
            backgroundTexture.SetPixel(0, y, Color.Lerp(AdjustNavyLight, AdjustNavy, y / 63f));
        }
        backgroundTexture.Apply();

        int buttonRadius = (int)Dp(28);
        int cardRadius = (int)Dp(16);
        buttonTexture = MakeRoundedTexture(buttonRadius, Color.white);
        buttonPressedTexture = MakeRoundedTexture(buttonRadius, new Color(0.84f, 0.86f, 0.91f));
        cardTexture = MakeRoundedTexture(cardRadius, Color.white);

        buttonShapeStyle = MakeShapeStyle(buttonTexture, buttonRadius);
        cardStyle = MakeShapeStyle(cardTexture, cardRadius);

        buttonStyle = MakeTextStyle(16, FontStyle.Bold, AdjustNavy, TextAnchor.MiddleCenter);
        buttonStyle.border = buttonShapeStyle.border;
        buttonStyle.normal.background = buttonTexture;
        buttonStyle.hover.background = buttonTexture;
        buttonStyle.hover.textColor = AdjustNavy;
        buttonStyle.active.background = buttonPressedTexture;
        buttonStyle.active.textColor = AdjustNavy;

        barTitleStyle = MakeTextStyle(20, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        titleStyle = MakeTextStyle(28, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        descriptionStyle = MakeTextStyle(16, FontStyle.Normal, new Color(1, 1, 1, 0.8f), TextAnchor.UpperCenter);
        sectionTitleStyle = MakeTextStyle(20, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
        dialogTitleStyle = MakeTextStyle(20, FontStyle.Bold, AdjustNavy, TextAnchor.UpperLeft);
        dialogMessageStyle = MakeTextStyle(14, FontStyle.Normal, new Color(0.11f, 0.11f, 0.12f), TextAnchor.UpperLeft);
        dialogMessageStyle.clipping = TextClipping.Clip;
        dialogButtonStyle = MakeTextStyle(14, FontStyle.Bold, AdjustNavy, TextAnchor.MiddleCenter);
        dialogButtonStyle.hover.textColor = AdjustNavy;
        dialogButtonStyle.active.textColor = AdjustNavyLight;
    }

    private void ReleaseUi()
    {
        Destroy(whiteTexture);
        Destroy(backgroundTexture);
        Destroy(buttonTexture);
        Destroy(buttonPressedTexture);
        Destroy(cardTexture);
        whiteTexture = null;
    }

    private GUIStyle MakeTextStyle(float size, FontStyle fontStyle, Color color, TextAnchor alignment)
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = (int)Dp(size);
        style.fontStyle = fontStyle;
        style.alignment = alignment;
        style.wordWrap = true;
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

    // A square with round corners. Unity stretches only its middle part (see GUIStyle.border),
    // so one texture gives a crisp rounded rectangle of any size.
    private Texture2D MakeRoundedTexture(int radius, Color color)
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
                float coverage = Mathf.Clamp01(radius - Vector2.Distance(pixel, centre) + 0.5f);
                texture.SetPixel(x, y, new Color(color.r, color.g, color.b, color.a * coverage));
            }
        }
        texture.Apply();
        return texture;
    }
}
