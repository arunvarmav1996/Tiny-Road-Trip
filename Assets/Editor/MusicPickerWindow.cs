using System.Reflection;
using TinyRoadTrip.Gameplay;
using UnityEditor;
using UnityEngine;

// Listen to the tracks in the music library and choose the menu and run music.
// In play mode a choice is heard in the game straight away, and it is kept after play mode ends.
public class MusicPickerWindow : EditorWindow
{
    private MusicLibrary library;
    private AudioClip previewing;
    private Vector2 scroll;

    [MenuItem("Tools/Tiny Road Trip/Music Picker")]
    public static void Open() => GetWindow<MusicPickerWindow>("Music Picker").minSize = new Vector2(430f, 380f);

    private void OnEnable() => library = AssetDatabase.LoadAssetAtPath<MusicLibrary>(AudioSetup.LibraryPath);

    private void OnDisable() => StopPreview();

    private void OnGUI()
    {
        if (library == null)
        {
            EditorGUILayout.HelpBox("No music library yet. Run Tools > Tiny Road Trip > Set Up Audio.", MessageType.Info);
            if (GUILayout.Button("Look again")) OnEnable();
            return;
        }

        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (MusicLibrary.Track track in library.tracks)
        {
            if (track.clip == null) continue;
            using (new EditorGUILayout.HorizontalScope())
            {
                bool playing = previewing == track.clip;
                if (GUILayout.Button(playing ? "Stop" : "Listen", GUILayout.Width(60f)))
                {
                    StopPreview();
                    if (!playing) StartPreview(track.clip);
                }
                GUILayout.Label($"{AudioSetup.ShortName(track.clip)}  ({track.clip.length:0} s)");
                GUILayout.FlexibleSpace();
                Choice(track.clip, "Menu", ref library.menuTrack);
                Choice(track.clip, "Run", ref library.runTrack);
            }
        }
        EditorGUILayout.EndScrollView();

        EditorGUI.BeginChangeCheck();
        float menu = EditorGUILayout.Slider("Menu level", library.menuLevel, 0f, 1f);
        float run = EditorGUILayout.Slider("Run level", library.runLevel, 0f, 1f);
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(library, "Music level");
            library.menuLevel = menu;
            library.runLevel = run;
            EditorUtility.SetDirty(library);
        }
        EditorGUILayout.HelpBox("Listen plays the raw file. For the real loudness, press Play in Unity and choose Menu or Run here.", MessageType.None);
    }

    private void Choice(AudioClip clip, string label, ref AudioClip slot)
    {
        bool chosen = slot == clip;
        if (GUILayout.Toggle(chosen, label, "Button", GUILayout.Width(60f)) == chosen || chosen) return;
        StopPreview();
        Undo.RecordObject(library, "Choose music");
        slot = clip;
        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssetIfDirty(library);
        if (Application.isPlaying && MusicPlayer.Instance != null) MusicPlayer.Instance.Refresh();
    }

    private void StartPreview(AudioClip clip)
    {
        previewing = clip;
        Preview("PlayPreviewClip", clip, 0, true);
    }

    private void StopPreview()
    {
        if (previewing == null) return;
        previewing = null;
        Preview("StopAllPreviewClips");
    }

    // Unity has no public call for the inspector's clip preview.
    private static void Preview(string method, params object[] args)
    {
        MethodInfo call = typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil")
            ?.GetMethod(method, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        if (call != null) call.Invoke(null, args);
        else Debug.LogWarning($"Music Picker: this Unity version has no AudioUtil.{method}; listen in the inspector instead.");
    }
}
