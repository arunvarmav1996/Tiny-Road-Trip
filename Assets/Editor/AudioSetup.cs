using System.Collections.Generic;
using System.IO;
using TinyRoadTrip.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Creates the music library and puts a music player in both scenes. Idempotent; track choices and music levels
// in an existing library are kept, effect volumes in the AudioManager are set back to the values below.
public static class AudioSetup
{
    public const string LibraryPath = "Assets/Data/Audio/MusicLibrary.asset";
    private const string Pack = "Assets/Fun Happy Beats Vol. 8/";
    private const string Prefix = "(Loop) juanjo_sound - ";

    // Loop version of each track and its measured loudness (dB RMS).
    private static readonly (string name, float loudness)[] Tracks =
    {
        ("peachflame", -10.3f), ("plibber", -13.0f), ("quident", -12.9f), ("shimto", -15.1f), ("sklorbat", -17.5f),
        ("thworb", -14.1f), ("vej", -16.7f), ("wazzel", -14.2f), ("wibrix", -17.3f), ("xiy", -14.3f),
    };
    private const float TargetLoudness = -17.5f; // the quietest track; volume can only go down from the file

    // Effects sit around the music: the engine loop is a bed, crashes and the game over tune are up front.
    private static readonly Dictionary<string, float> EffectVolumes = new Dictionary<string, float>
    {
        { "PlayerCrash", 0.9f }, { "GameOver", 0.6f }, { "Whoosh", 0.55f }, { "CarRev", 0.22f }, { "Siren", 0.4f },
    };

    [MenuItem("Tools/Tiny Road Trip/Set Up Audio")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        CreateLibrary();

        Scene menu = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        GameObject oldTheme = GameObject.Find("Audio Manager"); // played its clip once and then went silent
        if (oldTheme != null) Object.DestroyImmediate(oldTheme);
        PlacePlayer(MusicCue.Menu);
        EditorSceneManager.MarkSceneDirty(menu);
        EditorSceneManager.SaveScene(menu);

        Scene game = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        PlacePlayer(MusicCue.Run);
        BalanceEffects();
        EditorSceneManager.MarkSceneDirty(game);
        EditorSceneManager.SaveScene(game);
        Debug.Log("[AudioSetup] Done.");
    }

    public static string ShortName(AudioClip clip) => clip.name.Replace(Prefix, "");

    private static void CreateLibrary()
    {
        var library = AssetDatabase.LoadAssetAtPath<MusicLibrary>(LibraryPath);
        if (library == null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LibraryPath));
            AssetDatabase.Refresh();
            library = ScriptableObject.CreateInstance<MusicLibrary>();
            AssetDatabase.CreateAsset(library, LibraryPath);
        }

        library.tracks = new MusicLibrary.Track[Tracks.Length];
        for (int i = 0; i < Tracks.Length; i++)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Pack + Prefix + Tracks[i].name + ".wav");
            if (clip == null) throw new FileNotFoundException("Music track missing", Tracks[i].name);
            library.tracks[i] = new MusicLibrary.Track
            {
                clip = clip,
                gain = Mathf.Clamp01(Mathf.Pow(10f, (TargetLoudness - Tracks[i].loudness) / 20f)),
            };
            if (library.menuTrack == null && Tracks[i].name == "shimto") library.menuTrack = clip;
            if (library.runTrack == null && Tracks[i].name == "thworb") library.runTrack = clip;
        }
        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssets();
    }

    private static void PlacePlayer(MusicCue cue)
    {
        // Loaded here because opening a scene unloads assets nothing refers to yet.
        var library = AssetDatabase.LoadAssetAtPath<MusicLibrary>(LibraryPath);
        MusicPlayer player = Object.FindFirstObjectByType<MusicPlayer>();
        if (player == null) player = new GameObject("MusicPlayer").AddComponent<MusicPlayer>();
        var so = new SerializedObject(player);
        so.FindProperty("library").objectReferenceValue = library;
        so.FindProperty("sceneCue").enumValueIndex = (int)cue;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BalanceEffects()
    {
        var so = new SerializedObject(Object.FindFirstObjectByType<AudioManager>());
        SerializedProperty sounds = so.FindProperty("sounds");
        for (int i = sounds.arraySize - 1; i >= 0; i--)
        {
            SerializedProperty sound = sounds.GetArrayElementAtIndex(i);
            string name = sound.FindPropertyRelative("name").stringValue;
            if (name == "BackgroundMusic") sounds.DeleteArrayElementAtIndex(i); // MusicPlayer does this now
            else if (EffectVolumes.TryGetValue(name, out float volume)) sound.FindPropertyRelative("volume").floatValue = volume;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
