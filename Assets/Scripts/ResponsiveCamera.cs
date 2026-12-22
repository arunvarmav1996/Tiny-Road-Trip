
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ResponsiveCamera : MonoBehaviour
{
    [Header("Reference Game Resolution")]
    public float referenceWidth = 1080f;
    public float referenceHeight = 1920f;

    [Header("Original Camera Size")]
    public float referenceOrthographicSize = 5f;

    [Header("Safe Gameplay Area")]
    // Half-width (world units) that must always be visible: the road (2.81 each way) plus
    // a strip of scenery on each side. BackgroundScroller adds road copies above and below,
    // and the Spawner's lanes sit above the top of the view on every phone at this width.
    public float safeHalfWidth = 3.7f;

    private Camera cam;
    private int lastScreenWidth;
    private int lastScreenHeight;

    void Awake()
    {
        cam = GetComponent<Camera>();
        UpdateCamera();
    }

    void Update()
    {
        if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
            UpdateCamera();
    }

    void UpdateCamera()
    {
        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;

        if (!cam.orthographic || Screen.height == 0)
            return;

        float currentAspect =
            (float)Screen.width / Screen.height;

        // Never show less than the original view (keeps the vertical play area on
        // wide screens like iPad), and widen only when the screen is too narrow
        // to fit the lanes (tall phones).
        cam.orthographicSize = Mathf.Max(
            referenceOrthographicSize,
            safeHalfWidth / currentAspect);
    }
}
