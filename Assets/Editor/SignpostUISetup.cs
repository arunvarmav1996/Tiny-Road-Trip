using System.IO;
using TinyRoadTrip.Gameplay;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Builds the "beach signpost" look: main menu, settings, exit popup, HUD, pause, leave-run popup, game over, splash.
// Idempotent: boards are deleted and rebuilt, gameplay components and their references are kept.
// Running it again discards manual layout edits to those boards.
// Positions are written in the drawing's own units (1080 x 1920, y down), as in docs/ui-drafts/source/sprites.js.
public static class SignpostUISetup
{
    private const string MenuScene = "Assets/Scenes/MainMenu.unity";
    private const string GameScene = "Assets/Scenes/SampleScene.unity";
    private const string Art = "Assets/Sprites/UI/Signpost/";
    private const string FontPath = "Assets/Fonts Assets/LuckiestGuy-Regular SDF.asset";

    private static readonly Color Dark = new Color32(0x4a, 0x23, 0x16, 0xff);
    private static readonly Color Cream = new Color32(0xff, 0xf1, 0xcf, 0xff);
    private static readonly Color Rust = new Color32(0xa8, 0x3c, 0x17, 0xff);
    private static readonly Color DimColor = new Color(0.10f, 0.06f, 0.05f, 0.62f);

    private static readonly Vector2 Mid = new Vector2(0.5f, 0.5f);
    private static TMP_FontAsset font;

    [MenuItem("Tools/Tiny Road Trip/Set Up Signpost UI")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ImportArt();
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);

        Scene menu = EditorSceneManager.OpenScene(MenuScene);
        BuildMainMenu();
        EditorSceneManager.MarkSceneDirty(menu);
        EditorSceneManager.SaveScene(menu);

        Scene game = EditorSceneManager.OpenScene(GameScene);
        BuildGameplay();
        EditorSceneManager.MarkSceneDirty(game);
        EditorSceneManager.SaveScene(game);

        SetUpSplash();
        Debug.Log("[SignpostUISetup] Done.");
    }

    // ---------------------------------------------------------------- main menu

    private static void BuildMainMenu()
    {
        MainMenu menu = Object.FindFirstObjectByType<MainMenu>();
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        UseExpandScaler(canvas.gameObject);
        ClearChildren(canvas.transform);

        Picture("Background", canvas.transform, "menu_background", 1f, Vector2.zero);
        RectTransform safe = Stretch("SafeArea", canvas.transform);
        safe.gameObject.AddComponent<SafeAreaFitter>();

        RectTransform sign = Node("Signpost", safe, Vector2.zero, new Vector2(1080f, 1920f));
        Sway(Board("BestPlank", sign, "plank_info", Abs(540, 950), new Vector2(5, -13)), 0.5f, 5.1f, 0.3f);
        TMP_Text best = Label("Text", sign.Find("BestPlank"), "BEST 0.00 KM", 56, Dark, new Vector2(-5, 10), new Vector2(400, 90));
        Sway(Board("CoinPlank", sign, "plank_info", Abs(540, 1095), new Vector2(5, -13)), 0.5f, 4.4f, 0.7f);
        Transform coinPlank = sign.Find("CoinPlank");
        Picture("Coin", coinPlank, "icon_coin", 0.75f, new Vector2(-85, 13));
        TMP_Text coins = Label("Text", coinPlank, "0", 60, Dark, new Vector2(65, 10), new Vector2(200, 90));
        coins.alignment = TextAlignmentOptions.MidlineLeft;

        Button play = BoardButton("PlayButton", sign, "board_play", new Vector2(15, 225), 1f, menu.PlayGame, 40);
        Sway(play.GetComponent<RectTransform>(), 0.7f, 3.8f, 0f);
        Picture("Title", sign, "menu_title", 1f, new Vector2(5, 550));
        IdleSway car = Sway(Picture("Car", sign, "menu_car", 1f, new Vector2(305, 800)), 1.6f, 2.6f, 0.2f);
        SetVector(car, "travel", new Vector2(0f, 7f));

        Button gear = BoardButton("SettingsButton", safe, "stone_settings", new Vector2(-150, 150), 1f, menu.OpenSettings, 14);
        Button sound = SoundStone(safe, new Vector2(150, 150), 1f);
        foreach (Button stone in new[] { gear, sound })
        {
            var rt = (RectTransform)stone.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        }

        // Settings
        RectTransform settings = Popup("SettingsPanel", canvas.transform, "panel_settings", 850, out RectTransform board, menu.CloseSettings);
        Row(board, 850, 350, "MUSIC", SettingToggle.Setting.Music);
        Row(board, 850, 475, "SOUND EFFECTS", SettingToggle.Setting.Effects);
        Row(board, 850, 600, "VIBRATION", SettingToggle.Setting.Vibration);
        Label("Credits", board, "MADE BY PANDORA KREATIONS\nLETTERING: LUCKIEST GUY BY ASTIGMATIC", 28, Dark, In(850, 490, 712), new Vector2(660, 90));
        TMP_Text version = Label("Version", board, "VERSION", 28, Rust, In(850, 490, 790), new Vector2(660, 44));
        TMP_Text privacy = Label("PrivacyPolicy", board, "<u>PRIVACY POLICY</u>", 34, Rust, In(850, 490, 855), new Vector2(420, 70));
        privacy.raycastTarget = true;
        Button privacyButton = privacy.gameObject.AddComponent<Button>();
        privacyButton.targetGraphic = privacy;
        UnityEventTools.AddPersistentListener(privacyButton.onClick, new UnityAction(menu.OpenPrivacyPolicy));
        BoardButton("CloseButton", board, "stone_close", new Vector2(400, In(850, 0, 165).y), 0.72f, menu.CloseSettings, 14);

        // Leaving already?
        RectTransform exit = Popup("ExitPanel", canvas.transform, "panel_exit", 520, out board, menu.CloseExit);
        Label("Message", board, "THE ROAD WILL MISS YOU.", 44, Cream, In(520, 470, 335), new Vector2(720, 120));
        BoardButton("StayButton", board, "button_stay", In(520, 280, 520) + new Vector2(0, -17), 0.86f, menu.CloseExit, 20);
        BoardButton("LeaveButton", board, "button_leave", In(520, 660, 520) + new Vector2(0, -17), 0.86f, menu.QuitGame, 20);

        Set(menu, "settingsPanel", settings.gameObject);
        Set(menu, "exitPanel", exit.gameObject);
        Set(menu, "privacyButton", privacy.gameObject);
        Set(menu, "quitButton", null);

        MenuStats stats = canvas.GetComponent<MenuStats>();
        if (stats == null) stats = canvas.gameObject.AddComponent<MenuStats>();
        Set(stats, "bestText", best);
        Set(stats, "coinsText", coins);
        Set(stats, "versionText", version);

        AudioSource music = Object.FindFirstObjectByType<AudioSource>();
        if (music != null && music.GetComponent<MusicSource>() == null) music.gameObject.AddComponent<MusicSource>();

        settings.gameObject.SetActive(false);
        exit.gameObject.SetActive(false);
    }

    private static void Row(RectTransform board, float panelHeight, float y, string text, SettingToggle.Setting setting)
    {
        TMP_Text label = Label(text, board, text, 50, Dark, In(panelHeight, 375, y), new Vector2(400, 90));
        label.alignment = TextAlignmentOptions.MidlineLeft;
        var toggle = Picture("Switch", label.transform, "toggle_on", 0.9f, new Vector2(335, -4));
        Image image = toggle.GetComponent<Image>();
        image.raycastTarget = true;
        Button button = toggle.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        toggle.gameObject.AddComponent<PressSquash>();
        SettingToggle st = toggle.gameObject.AddComponent<SettingToggle>();
        var so = new SerializedObject(st);
        so.FindProperty("setting").enumValueIndex = (int)setting;
        so.ApplyModifiedPropertiesWithoutUndo();
        Set(st, "image", image);
        Set(st, "onSprite", Load("toggle_on"));
        Set(st, "offSprite", Load("toggle_off"));
        UnityEventTools.AddPersistentListener(button.onClick, new UnityAction(st.Toggle));
    }

    // ---------------------------------------------------------------- gameplay scene

    private static void BuildGameplay()
    {
        GameManager game = Object.FindFirstObjectByType<GameManager>();
        PauseManager pause = Object.FindFirstObjectByType<PauseManager>();
        BuildHud(pause);
        BuildPause(pause);
        BuildGameOver(game, pause);
    }

    private static void BuildHud(PauseManager pause)
    {
        Transform hud = GameObject.Find("HUD").transform;
        UseExpandScaler(hud.gameObject); // full 1080 units across on tall phones, so the planks never touch
        Transform bar = hud.Find("SafeArea/TopBar");
        SetFloat(bar.GetComponent<TopBarLayout>(), "backgroundAlpha", 0f);
        bar.GetComponent<TopBarLayout>().Apply();

        // Coins
        Transform coinPanel = bar.Find("Left/CoinPanel");
        coinPanel.GetComponent<Image>().enabled = false;
        Plank(coinPanel, "plank_hud", 0.86f, 1.24f, new Vector2(5, -10));
        Style(coinPanel.Find("CoinIcon"), "icon_coin", new Vector2(70, 70));
        Place(coinPanel.Find("CoinIcon"), new Vector2(58, -58));
        TextStyle(coinPanel.Find("RunCoins"), 56, Dark);
        Place(coinPanel.Find("RunCoins"), new Vector2(104, -12));
        TextStyle(coinPanel.Find("TotalCoins"), 25, Rust);
        Place(coinPanel.Find("TotalCoins"), new Vector2(106, -82));

        // Distance
        Transform center = bar.Find("Center");
        Plank(center, "plank_hud", 1.02f, 1.24f, new Vector2(5, -10));
        TextStyle(center.Find("ScoreUI"), 66, Dark);

        // Pause stone
        Transform pauseButton = bar.Find("Right/PauseButton");
        Style(pauseButton, "stone_pause", new Vector2(168, 168));
        ((RectTransform)pauseButton).anchoredPosition = new Vector2(14f, -4f);
        foreach (string glyph in new[] { "BarLeft", "BarRight" })
            if (pauseButton.Find(glyph) != null) Object.DestroyImmediate(pauseButton.Find(glyph).gameObject);
        if (pauseButton.GetComponent<PressSquash>() == null) pauseButton.gameObject.AddComponent<PressSquash>();

        // Power-up timers
        Transform list = hud.Find("SafeArea/BelowBar/PowerUps");
        string[,] slots = { { "Slot_SlowTime", "stone_slow" }, { "Slot_Shield", "stone_shield" }, { "Slot_Nitro", "stone_nitro" }, { "Slot_CoinMagnet", "stone_magnet" } };
        for (int i = 0; i < slots.GetLength(0); i++)
        {
            Transform slot = list.Find(slots[i, 0]);
            slot.GetComponent<Image>().enabled = false;
            Plank(slot, "plank_powerup", 1.02f, 1.12f, new Vector2(-6, -8));
            Style(slot.Find("Icon"), slots[i, 1], new Vector2(104, 104));
            slot.Find("Icon/Glyph").gameObject.SetActive(false);
            TextStyle(slot.Find("Label"), 34, Cream);
            Place(slot.Find("Label"), new Vector2(104, -12));
            Place(slot.Find("Bar"), new Vector2(104, 14));
            Style(slot.Find("Bar"), "bar_back", new Vector2(188, 26));
            Transform fill = slot.Find("Bar/Fill");
            fill.GetComponent<Image>().sprite = Load("bar_fill");
            var rt = (RectTransform)fill;
            rt.offsetMin = new Vector2(8, 7);
            rt.offsetMax = new Vector2(-8, -7);
        }

        var so = new SerializedObject(pause);
        SerializedProperty canvases = so.FindProperty("hudCanvases");
        canvases.arraySize = 2;
        canvases.GetArrayElementAtIndex(0).objectReferenceValue = hud.GetComponent<Canvas>();
        canvases.GetArrayElementAtIndex(1).objectReferenceValue = GameObject.Find("CollectiblesHUD").GetComponent<Canvas>();
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildPause(PauseManager pause)
    {
        GameObject ui = GameObject.Find("PauseUI");
        UseExpandScaler(ui);
        foreach (string old in new[] { "PausePanel", "LeavePanel" })
            if (ui.transform.Find(old) != null) Object.DestroyImmediate(ui.transform.Find(old).gameObject);

        RectTransform panel = Popup("PausePanel", ui.transform, "panel_pause", 860, out RectTransform board, null);
        BoardButton("ResumeButton", board, "button_resume", In(860, 470, 340) + new Vector2(0, -20), 1f, pause.Resume, 20);
        BoardButton("RestartButton", board, "button_restart", In(860, 470, 515) + new Vector2(0, -20), 1f, pause.Restart, 20);
        BoardButton("MenuButton", board, "button_main_menu", In(860, 470, 675) + new Vector2(0, -20), 1f, pause.MainMenu, 20);
        SoundStone(board, In(860, 470, 858), 0.82f);

        RectTransform leave = Popup("LeavePanel", ui.transform, "panel_leave_run", 520, out board, pause.CancelLeave);
        Label("Message", board, "THIS RUN ENDS HERE.\nCOINS AND DISTANCE ARE SAVED.", 40, Cream, In(520, 470, 335), new Vector2(720, 130));
        BoardButton("StayButton", board, "button_stay", In(520, 280, 520) + new Vector2(0, -17), 0.86f, pause.CancelLeave, 20);
        BoardButton("LeaveButton", board, "button_leave", In(520, 660, 520) + new Vector2(0, -17), 0.86f, pause.ConfirmLeave, 20);

        Set(pause, "pausePanel", panel.gameObject);
        Set(pause, "leavePanel", leave.gameObject);
        panel.gameObject.SetActive(false);
        leave.gameObject.SetActive(false);
    }

    private static void BuildGameOver(GameManager game, PauseManager pause)
    {
        Transform ui = game.GameOverUI.transform;
        UseExpandScaler(ui.gameObject);
        ui.GetComponent<Canvas>().sortingOrder = 4; // above the HUD, below the pause screen

        // The four result rows are kept: GameOverSummary points at them.
        Transform rows = FindDeep(ui, "Summary");
        rows.SetParent(ui, false);
        for (int i = ui.childCount - 1; i >= 0; i--)
            if (ui.GetChild(i) != rows) Object.DestroyImmediate(ui.GetChild(i).gameObject);

        Dim(ui, null);
        const float h = 980;
        RectTransform board = Picture("Board", ui, "panel_game_over", 1f, Vector2.zero);
        board.GetComponent<Image>().raycastTarget = true;
        board.gameObject.AddComponent<PanelDrop>();
        rows.SetParent(board, false);
        Place(rows, In(h, 490, 478));
        string[] names = { "Distance", "Best", "Coins", "BestCombo" };
        for (int i = 0; i < names.Length; i++)
        {
            Transform row = rows.Find(names[i]);
            Place(row, new Vector2(0, 142 - i * 95));
            ((RectTransform)row).sizeDelta = new Vector2(600, 90);
            TextStyle(row.Find("Label"), 50, Dark);
            TextStyle(row.Find("Value"), 58, Rust);
        }

        RectTransform badge = Picture("NewBestBadge", board, "badge_new_best", 0.7f, In(h, 800, 240));
        badge.gameObject.SetActive(false);
        BoardButton("RestartButton", board, "button_drive_again", In(h, 490, 815) + new Vector2(0, -20), 1f, game.RestartGame, 20);
        BoardButton("MenuButton", board, "button_main_menu", In(h, 490, 990) + new Vector2(0, -20), 1f, pause.ConfirmLeave, 20);
        Set(ui.GetComponent<GameOverSummary>(), "newBestBadge", badge);
    }

    // ---------------------------------------------------------------- splash

    private static void SetUpSplash()
    {
        PlayerSettings.SplashScreen.show = true;
        PlayerSettings.SplashScreen.showUnityLogo = false;
        PlayerSettings.SplashScreen.backgroundColor = new Color32(0x3f, 0xa9, 0xb8, 0xff);
        PlayerSettings.SplashScreen.overlayOpacity = 0f;
        PlayerSettings.SplashScreen.blurBackgroundImage = false;
        PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Static;
        PlayerSettings.SplashScreen.logos = new[] { PlayerSettings.SplashScreenLogo.Create(2f, Load("splash_logo")) };
        AssetDatabase.SaveAssets();
    }

    // ---------------------------------------------------------------- building blocks

    // Drawing coordinates on the 1080 x 1920 page to canvas coordinates around its centre.
    private static Vector2 Abs(float x, float y) => new Vector2(x - 540f, 960f - y);

    // Drawing coordinates on a popup panel of the given board height (its picture is height + 220, starting at y 20).
    private static Vector2 In(float height, float x, float y) =>
        new Vector2(x == 0f ? 0f : x - (height == 520f || height == 860f ? 470f : 490f), (height + 220f) * 0.5f - (y - 20f));

    private static RectTransform Popup(string name, Transform parent, string sprite, float height, out RectTransform board, UnityAction onDim)
    {
        RectTransform root = Stretch(name, parent);
        Dim(root, onDim);
        board = Picture("Board", root, sprite, 1f, Vector2.zero);
        board.GetComponent<Image>().raycastTarget = true; // a tap on the wood must not reach the dim behind it
        board.gameObject.AddComponent<PanelDrop>();
        return root;
    }

    private static void Dim(Transform parent, UnityAction onClick)
    {
        RectTransform dim = Stretch("Dim", parent);
        dim.SetAsFirstSibling();
        Image image = dim.gameObject.AddComponent<Image>();
        image.color = DimColor;
        if (onClick == null) return;
        Button button = dim.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        UnityEventTools.AddPersistentListener(button.onClick, onClick);
    }

    private static Button SoundStone(Transform parent, Vector2 position, float scale)
    {
        RectTransform rt = Picture("SoundButton", parent, "stone_sound", scale, position);
        VolumeToggle volume = rt.gameObject.AddComponent<VolumeToggle>();
        Set(volume, "icon", rt.GetComponent<Image>());
        Set(volume, "onSprite", Load("stone_sound"));
        Set(volume, "mutedSprite", Load("stone_sound_off"));
        return MakeButton(rt, volume.Toggle, 14);
    }

    private static Button BoardButton(string name, Transform parent, string sprite, Vector2 position, float scale, UnityAction onClick, float edge) =>
        MakeButton(Picture(name, parent, sprite, scale, position), onClick, edge);

    // edge: how much of the picture's transparent border should not react to taps.
    private static Button MakeButton(RectTransform rt, UnityAction onClick, float edge)
    {
        Image image = rt.GetComponent<Image>();
        image.raycastTarget = true;
        image.raycastPadding = Vector4.one * edge;
        Button button = rt.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        rt.gameObject.AddComponent<PressSquash>();
        UnityEventTools.AddPersistentListener(button.onClick, onClick);
        return button;
    }

    private static RectTransform Board(string name, Transform parent, string sprite, Vector2 position, Vector2 pictureOffset) =>
        Picture(name, parent, sprite, 1f, position + pictureOffset);

    private static void Plank(Transform parent, string sprite, float scaleX, float scaleY, Vector2 offset)
    {
        Transform old = parent.Find("Plank");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        RectTransform rt = Picture("Plank", parent, sprite, 1f, offset);
        rt.sizeDelta = new Vector2(rt.sizeDelta.x * scaleX, rt.sizeDelta.y * scaleY);
        rt.SetAsFirstSibling();
    }

    private static RectTransform Picture(string name, Transform parent, string sprite, float scale, Vector2 position)
    {
        Sprite s = Load(sprite);
        // Sprites are drawn at 1.5 pixels per unit, except the ones listed here.
        float density = sprite == "menu_background" || sprite.StartsWith("bar_") ? 1f : 1.5f;
        if (sprite == "stone_slow" || sprite == "stone_shield" || sprite == "stone_nitro" || sprite == "stone_magnet") density = 1f;
        RectTransform rt = Node(name, parent, position, s.rect.size / density * scale);
        Image image = rt.gameObject.AddComponent<Image>();
        image.sprite = s;
        image.raycastTarget = false;
        return rt;
    }

    private static RectTransform Node(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform)) { layer = LayerMask.NameToLayer("UI") };
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = Mid;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
        return rt;
    }

    private static RectTransform Stretch(string name, Transform parent)
    {
        RectTransform rt = Node(name, parent, Vector2.zero, Vector2.zero);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        return rt;
    }

    private static TMP_Text Label(string name, Transform parent, string text, float size, Color color, Vector2 position, Vector2 box)
    {
        var tmp = Node(name, parent, position, box).gameObject.AddComponent<TextMeshProUGUI>();
        tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.enableAutoSizing = true; // long numbers shrink instead of leaving the plank
        tmp.fontSizeMax = size;
        tmp.fontSizeMin = size * 0.5f;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static IdleSway Sway(RectTransform rt, float degrees, float period, float phase)
    {
        IdleSway sway = rt.gameObject.AddComponent<IdleSway>();
        SetFloat(sway, "degrees", degrees);
        SetFloat(sway, "period", period);
        SetFloat(sway, "phase", phase);
        return sway;
    }

    private static void Style(Transform t, string sprite, Vector2 size)
    {
        Image image = t.GetComponent<Image>();
        image.sprite = Load(sprite);
        image.color = Color.white;
        image.type = Image.Type.Simple;
        ((RectTransform)t).sizeDelta = size;
    }

    private static void TextStyle(Transform t, float size, Color color)
    {
        TMP_Text text = t.GetComponent<TMP_Text>();
        text.font = font;
        text.fontSharedMaterial = font.material;
        text.enableVertexGradient = false;
        text.fontSize = size;
        text.fontSizeMax = size;
        text.color = color;
    }

    private static void Place(Transform t, Vector2 position) => ((RectTransform)t).anchoredPosition = position;

    // The design area always fits: tall phones get more sky and sand, tablets more beach at the sides.
    private static void UseExpandScaler(GameObject canvas)
    {
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
    }

    private static void ClearChildren(Transform t)
    {
        for (int i = t.childCount - 1; i >= 0; i--) Object.DestroyImmediate(t.GetChild(i).gameObject);
    }

    private static Transform FindDeep(Transform root, string name)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
    }

    private static Sprite Load(string name)
    {
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(Art + name + ".png");
        if (s == null) throw new FileNotFoundException("Signpost art missing", Art + name + ".png");
        return s;
    }

    private static void ImportArt()
    {
        AssetDatabase.Refresh();
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Art.TrimEnd('/') }))
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
            if (importer.textureType == TextureImporterType.Sprite && importer.maxTextureSize == 4096 && !importer.mipmapEnabled) continue;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 4096;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
        }
    }

    private static void Set(Object target, string property, Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(property).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetFloat(Object target, string property, float value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(property).floatValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetVector(Object target, string property, Vector2 value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(property).vector2Value = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
