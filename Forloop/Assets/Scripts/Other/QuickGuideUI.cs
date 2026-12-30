using UnityEngine;
using UnityEngine.SceneManagement;

public class QuickGuideUI : MonoBehaviour
{
    public static QuickGuideUI instance;
    public static bool IsGuideOpen { get; private set; } = true;
    public static bool IsVictory { get; private set; }
    public static bool IsDefeat { get; private set; }
    public static int EnemiesDefeated { get; set; }

    public static void EnsureExists()
    {
        if (instance != null) return;
        GameObject go = new GameObject("QuickGuideUI");
        instance = go.AddComponent<QuickGuideUI>();
        DontDestroyOnLoad(go);
    }

    public static void ShowVictory()
    {
        EnsureExists();
        IsVictory = true;
        IsDefeat = false;
        IsGuideOpen = false;
        GameAudio.PlayVictory();
    }

    public static void ShowDefeat()
    {
        EnsureExists();
        IsDefeat = true;
        IsVictory = false;
        IsGuideOpen = false;
        GameAudio.PlayDefeat();
    }

    public static void RestartGame()
    {
        IsVictory = false;
        IsDefeat = false;
        IsGuideOpen = false;
        EnemiesDefeated = 0;
        SceneManager.LoadScene("Main");
    }

    Texture2D _bgTex;
    Texture2D _cardTex;
    Texture2D _accentTex;
    Texture2D _btnTex;
    Texture2D _btnHoverTex;
    Texture2D _hpBgTex;
    Texture2D _playerHpTex;
    Texture2D _enemyHpTex;
    Texture2D _winAccentTex;
    Texture2D _loseAccentTex;
    Texture2D _damageFlashTex;
    float _damageFlashAlpha;

    public static void TriggerDamageFlash()
    {
        EnsureExists();
        instance._damageFlashAlpha = 0.55f;
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        IsGuideOpen = true;
        IsVictory = false;
        IsDefeat = false;
        EnemiesDefeated = 0;

        _bgTex = MakeTex(new Color(0.03f, 0.04f, 0.07f, 0.80f));
        _cardTex = MakeTex(new Color(0.09f, 0.11f, 0.16f, 0.96f));
        _accentTex = MakeTex(new Color(0.16f, 0.82f, 0.95f, 1f));
        _btnTex = MakeTex(new Color(0.14f, 0.72f, 0.86f, 1f));
        _btnHoverTex = MakeTex(new Color(0.22f, 0.88f, 1f, 1f));
        _hpBgTex = MakeTex(new Color(0.14f, 0.15f, 0.2f, 0.92f));
        _playerHpTex = MakeTex(new Color(0.2f, 0.88f, 0.45f, 1f));
        _enemyHpTex = MakeTex(new Color(0.92f, 0.24f, 0.24f, 1f));
        _winAccentTex = MakeTex(new Color(0.2f, 0.92f, 0.5f, 1f));
        _loseAccentTex = MakeTex(new Color(0.95f, 0.28f, 0.28f, 1f));
        _damageFlashTex = MakeTex(new Color(0.95f, 0.1f, 0.1f, 1f));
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
        if (_damageFlashAlpha > 0f)
            _damageFlashAlpha = Mathf.Max(0f, _damageFlashAlpha - Time.deltaTime * 2.2f);

        if (IsVictory || IsDefeat)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.R))
                RestartGame();
            return;
        }

        if (IsGuideOpen)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape))
                IsGuideOpen = false;
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.H))
                IsGuideOpen = true;
            else if (Input.GetKeyDown(KeyCode.R))
                RestartGame();
        }
    }

    void OnGUI()
    {
        if (IsVictory)
        {
            DrawEndOverlay("VICTORY!", "You reached the end of the board!", _winAccentTex, "PLAY AGAIN  [Space / R]");
            return;
        }

        if (IsDefeat)
        {
            DrawEndOverlay("DEFEATED", "You fell in the combat arena.", _loseAccentTex, "RETRY  [Space / R]");
            return;
        }

        if (IsGuideOpen)
        {
            DrawGuideOverlay();
        }
        else
        {
            DrawHudBar();
            DrawFightHealthBars();
        }

        if (_damageFlashAlpha > 0f && _damageFlashTex != null)
        {
            Color prev = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, _damageFlashAlpha);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _damageFlashTex);
            GUI.color = prev;
        }
    }

    void DrawHudBar()
    {
        bool inFight = LocationManager.instance != null;
        bool playerTurn = !inFight && PlayerCharacterBase._currentPlayer != null && PlayerCharacterBase._currentPlayer.IsPlayerTurn;
        string status = inFight
            ? "COMBAT ARENA - WASD/Space: Move & Jump | Click: Shoot"
            : (playerTurn ? "YOUR TURN - Click tile | [W/S/V] View" : "OPPONENT TURN...");

        Rect bar = new Rect(14f, 14f, 470f, 34f);
        GUI.DrawTexture(bar, _cardTex);
        GUI.DrawTexture(new Rect(bar.x, bar.y, 4f, bar.height), _accentTex);

        GUIStyle s = new GUIStyle(GUI.skin.label);
        s.fontSize = 13;
        s.fontStyle = FontStyle.Bold;
        s.alignment = TextAnchor.MiddleLeft;
        s.normal.textColor = inFight
            ? new Color(1f, 0.72f, 0.35f, 1f)
            : (playerTurn ? new Color(0.45f, 0.96f, 1f, 1f) : new Color(0.85f, 0.85f, 0.9f, 0.9f));
        GUI.Label(new Rect(bar.x + 12f, bar.y, bar.width - 135f, bar.height), status, s);

        GUIStyle hint = new GUIStyle(GUI.skin.label);
        hint.fontSize = 12;
        hint.alignment = TextAnchor.MiddleRight;
        hint.normal.textColor = new Color(0.7f, 0.75f, 0.82f, 1f);
        GUI.Label(new Rect(bar.xMax - 128f, bar.y, 118f, bar.height), "[H] Guide  [R] Reset", hint);
    }

    void DrawFightHealthBars()
    {
        if (PlayerBase.instance != null && PlayerBase.instance.MaxHealth > 0f)
        {
            float pct = Mathf.Clamp01(PlayerBase.instance.CurrentHealth / PlayerBase.instance.MaxHealth);
            DrawBar(new Rect(14f, 56f, 210f, 24f), pct, _playerHpTex,
                $"PLAYER HP: {Mathf.CeilToInt(PlayerBase.instance.CurrentHealth)} / {Mathf.CeilToInt(PlayerBase.instance.MaxHealth)}");
        }

        if (EnemyFightBase.currentEnemy != null && EnemyFightBase.currentEnemy.MaxHealth > 0)
        {
            float pct = Mathf.Clamp01((float)EnemyFightBase.currentEnemy.currentHealth / EnemyFightBase.currentEnemy.MaxHealth);
            DrawBar(new Rect(Screen.width - 224f, 14f, 210f, 26f), pct, _enemyHpTex,
                $"BOSS HP: {Mathf.Max(0, EnemyFightBase.currentEnemy.currentHealth)} / {EnemyFightBase.currentEnemy.MaxHealth}");
        }
    }

    void DrawBar(Rect rect, float pct, Texture2D fillTex, string label)
    {
        GUI.DrawTexture(rect, _hpBgTex);
        if (pct > 0f)
            GUI.DrawTexture(new Rect(rect.x + 2f, rect.y + 2f, (rect.width - 4f) * pct, rect.height - 4f), fillTex);

        GUIStyle s = new GUIStyle(GUI.skin.label);
        s.fontSize = 12;
        s.fontStyle = FontStyle.Bold;
        s.alignment = TextAnchor.MiddleCenter;
        s.normal.textColor = Color.white;
        GUI.Label(rect, label, s);
    }

    void DrawGuideOverlay()
    {
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _bgTex);

        float w = Mathf.Min(500f, Screen.width - 40f);
        float h = 375f;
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
            "<b>• Move Figure:</b>  <color=#5CEEFF>Click</color> a highlighted tile on the board\n\n" +
            "<b>• Camera View:</b>  <color=#5CEEFF>W / S</color> or <color=#5CEEFF>V</color> to toggle Top-Down & Normal view\n\n" +
            "<b>• Danger Preview:</b>  <color=#FF6666>Red</color> markers show where enemies move next\n\n" +
            "<b>• Combat Arena:</b>  <color=#5CEEFF>W A S D / Space</color> to move & jump, <color=#5CEEFF>Left Click</color> to shoot\n\n" +
            "<b>• Objective:</b>  Reach the far row (row 8) & defeat enemies!";

        GUI.Label(new Rect(card.x + 28f, card.y + 92f, card.width - 56f, 200f), guideText, bodyStyle);

        Rect btnRect = new Rect(card.x + (card.width - 200f) * 0.5f, card.yMax - 64f, 200f, 42f);
        GUIStyle btnStyle = new GUIStyle(GUI.skin.button);
        btnStyle.fontSize = 15;
        btnStyle.fontStyle = FontStyle.Bold;
        btnStyle.normal.textColor = new Color(0.05f, 0.08f, 0.12f, 1f);
        btnStyle.normal.background = _btnTex;
        btnStyle.hover.background = _btnHoverTex;
        btnStyle.hover.textColor = Color.black;

        if (GUI.Button(btnRect, "START GAME  [Space]", btnStyle))
            IsGuideOpen = false;
    }

    void DrawEndOverlay(string title, string subtitle, Texture2D accent, string buttonText)
    {
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _bgTex);

        float w = Mathf.Min(440f, Screen.width - 40f);
        float h = 250f;
        Rect card = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);

        GUI.DrawTexture(card, _cardTex);
        GUI.DrawTexture(new Rect(card.x, card.y, card.width, 5f), accent);

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 30;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(card.x, card.y + 26f, card.width, 42f), title, titleStyle);

        GUIStyle subStyle = new GUIStyle(GUI.skin.label);
        subStyle.fontSize = 15;
        subStyle.alignment = TextAnchor.MiddleCenter;
        subStyle.normal.textColor = new Color(0.85f, 0.9f, 0.95f, 1f);
        GUI.Label(new Rect(card.x + 20f, card.y + 78f, card.width - 40f, 28f), subtitle, subStyle);

        int steps = ChessSystem.instance != null ? ChessSystem.currentStep : 0;
        GUIStyle statsStyle = new GUIStyle(GUI.skin.label);
        statsStyle.fontSize = 13;
        statsStyle.alignment = TextAnchor.MiddleCenter;
        statsStyle.normal.textColor = new Color(0.62f, 0.86f, 0.95f, 1f);
        GUI.Label(new Rect(card.x, card.y + 114f, card.width, 24f),
            $"Turns: {steps}   |   Enemies Defeated: {EnemiesDefeated}", statsStyle);

        Rect btnRect = new Rect(card.x + (card.width - 210f) * 0.5f, card.yMax - 68f, 210f, 44f);
        GUIStyle btnStyle = new GUIStyle(GUI.skin.button);
        btnStyle.fontSize = 15;
        btnStyle.fontStyle = FontStyle.Bold;
        btnStyle.normal.textColor = new Color(0.05f, 0.08f, 0.12f, 1f);
        btnStyle.normal.background = _btnTex;
        btnStyle.hover.background = _btnHoverTex;
        btnStyle.hover.textColor = Color.black;

        if (GUI.Button(btnRect, buttonText, btnStyle))
            RestartGame();
    }
}
