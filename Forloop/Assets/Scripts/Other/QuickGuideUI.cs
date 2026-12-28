using UnityEngine;

public class QuickGuideUI : MonoBehaviour
{
    public static QuickGuideUI instance;
    public static bool IsGuideOpen { get; private set; } = true;

    public static void EnsureExists()
    {
        if (instance != null) return;
        GameObject go = new GameObject("QuickGuideUI");
        instance = go.AddComponent<QuickGuideUI>();
        DontDestroyOnLoad(go);
    }

    Texture2D _bgTex;
    Texture2D _cardTex;
    Texture2D _accentTex;
    Texture2D _btnTex;
    Texture2D _btnHoverTex;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        IsGuideOpen = true;

        _bgTex = MakeTex(new Color(0.03f, 0.04f, 0.07f, 0.78f));
        _cardTex = MakeTex(new Color(0.09f, 0.11f, 0.16f, 0.96f));
        _accentTex = MakeTex(new Color(0.16f, 0.82f, 0.95f, 1f));
        _btnTex = MakeTex(new Color(0.14f, 0.72f, 0.86f, 1f));
        _btnHoverTex = MakeTex(new Color(0.22f, 0.88f, 1f, 1f));
    }

    Texture2D MakeTex(Color c)
    {
        Texture2D t = new Texture2D(1, 1);
        t.SetPixel(0, 0, c);
        t.Apply();
        return t;
    }

    void Update()
    {
        if (IsGuideOpen)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape))
            {
                IsGuideOpen = false;
            }
        }
        else if (Input.GetKeyDown(KeyCode.H))
        {
            IsGuideOpen = true;
        }
    }

    void OnGUI()
    {
        if (IsGuideOpen)
        {
            DrawGuideOverlay();
        }
        else
        {
            DrawHudBar();
        }
    }

    void DrawHudBar()
    {
        bool playerTurn = PlayerCharacterBase._currentPlayer != null && PlayerCharacterBase._currentPlayer.IsPlayerTurn;
        string status = playerTurn
            ? "YOUR TURN - WASD / Arrows or Click tile"
            : "OPPONENT TURN...";

        Rect bar = new Rect(14f, 14f, 430f, 34f);
        GUI.DrawTexture(bar, _cardTex);
        GUI.DrawTexture(new Rect(bar.x, bar.y, 4f, bar.height), _accentTex);

        GUIStyle s = new GUIStyle(GUI.skin.label);
        s.fontSize = 13;
        s.fontStyle = FontStyle.Bold;
        s.alignment = TextAnchor.MiddleLeft;
        s.normal.textColor = playerTurn ? new Color(0.45f, 0.96f, 1f, 1f) : new Color(0.85f, 0.85f, 0.9f, 0.9f);
        GUI.Label(new Rect(bar.x + 12f, bar.y, bar.width - 75f, bar.height), status, s);

        GUIStyle hint = new GUIStyle(GUI.skin.label);
        hint.fontSize = 12;
        hint.alignment = TextAnchor.MiddleRight;
        hint.normal.textColor = new Color(0.7f, 0.75f, 0.82f, 1f);
        GUI.Label(new Rect(bar.xMax - 72f, bar.y, 62f, bar.height), "[H] Guide", hint);
    }

    void DrawGuideOverlay()
    {
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _bgTex);

        float w = Mathf.Min(500f, Screen.width - 40f);
        float h = 340f;
        Rect card = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);

        GUI.DrawTexture(card, _cardTex);
        GUI.DrawTexture(new Rect(card.x, card.y, card.width, 4f), _accentTex);

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 26;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(card.x, card.y + 18f, card.width, 36f), "FORLOOP - QUICK GUIDE", titleStyle);

        GUIStyle subStyle = new GUIStyle(GUI.skin.label);
        subStyle.fontSize = 13;
        subStyle.alignment = TextAnchor.MiddleCenter;
        subStyle.normal.textColor = new Color(0.6f, 0.88f, 0.96f, 1f);
        GUI.Label(new Rect(card.x, card.y + 52f, card.width, 22f), "Tactical Board + Action Arena", subStyle);

        GUIStyle bodyStyle = new GUIStyle(GUI.skin.label);
        bodyStyle.fontSize = 14;
        bodyStyle.richText = true;
        bodyStyle.wordWrap = true;
        bodyStyle.normal.textColor = new Color(0.92f, 0.94f, 0.97f, 1f);

        string guideText =
            "<b>• Move on Board:</b>  <color=#5CEEFF>W A S D</color> / <color=#5CEEFF>Arrow Keys</color> or <color=#5CEEFF>Click</color> a glowing tile\n\n" +
            "<b>• Camera View:</b>  <color=#5CEEFF>Up / Down</color> or <color=#5CEEFF>Scroll</color> to switch Board & Overview\n\n" +
            "<b>• Combat Arena:</b>  <color=#5CEEFF>W A S D / Space</color> to move & jump, <color=#5CEEFF>Left Click</color> to shoot\n\n" +
            "<b>• Objective:</b>  Cross the board & defeat enemies in your path";

        GUI.Label(new Rect(card.x + 28f, card.y + 92f, card.width - 56f, 165f), guideText, bodyStyle);

        Rect btnRect = new Rect(card.x + (card.width - 200f) * 0.5f, card.yMax - 64f, 200f, 42f);
        GUIStyle btnStyle = new GUIStyle(GUI.skin.button);
        btnStyle.fontSize = 15;
        btnStyle.fontStyle = FontStyle.Bold;
        btnStyle.normal.textColor = new Color(0.05f, 0.08f, 0.12f, 1f);
        btnStyle.normal.background = _btnTex;
        btnStyle.hover.background = _btnHoverTex;
        btnStyle.hover.textColor = Color.black;

        if (GUI.Button(btnRect, "START GAME  [Space]", btnStyle))
        {
            IsGuideOpen = false;
        }
    }
}
