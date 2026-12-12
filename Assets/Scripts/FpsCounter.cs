using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Hidden FPS counter toggled with F3 for performance testing. Zero allocations when hidden.
/// </summary>
public class FpsCounter : MonoBehaviour
{
    private static FpsCounter _instance;
    private GameObject _panel;
    private Text _fpsText;
    private bool _visible;
    private float _timer;
    private int _frames;
    private readonly StringBuilder _sb = new StringBuilder(16);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        if (_instance != null) return;
        var go = new GameObject("FpsCounter");
        _instance = go.AddComponent<FpsCounter>();
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        _panel = new GameObject("FpsPanel");
        _panel.transform.SetParent(transform, false);
        var rt = _panel.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-16f, -16f);
        rt.sizeDelta = new Vector2(140f, 40f);

        _panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);

        var txtGo = new GameObject("FpsText");
        txtGo.transform.SetParent(_panel.transform, false);
        var trt = txtGo.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        _fpsText = txtGo.AddComponent<Text>();
        _fpsText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        _fpsText.fontSize = 22;
        _fpsText.color = new Color(0.4f, 1f, 0.5f, 1f);
        _fpsText.alignment = TextAnchor.MiddleCenter;

        _panel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.f3Key.wasPressedThisFrame)
        {
            _visible = !_visible;
            _panel.SetActive(_visible);
            _timer = 0f;
            _frames = 0;
        }

        if (!_visible) return;

        _timer += Time.unscaledDeltaTime;
        _frames++;
        if (_timer >= 0.25f)
        {
            int fps = Mathf.RoundToInt(_frames / _timer);
            _sb.Clear();
            _sb.Append("FPS: ");
            _sb.Append(fps);
            _fpsText.text = _sb.ToString();
            _timer = 0f;
            _frames = 0;
        }
    }
}
