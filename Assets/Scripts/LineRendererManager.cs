using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineRendererManager : MonoBehaviour
{
    public static LineRendererManager Instance { get; private set; }

    [Header("軌跡の目印の設定")]
    [SerializeField]
    private GameObject _makerPrefab;
    [SerializeField]
    private float _makerDistance = 5f;
    [SerializeField]
    private MouseCollManager _mouseCollManager;
    [SerializeField]
    private Material _lineMaterial;

    private List<LineRenderer> _lines = new List<LineRenderer>();
    private LineRenderer _currentLineRenderer;
    private GameObject _currentMarker;
    private Vector3 _currentMarkerPosition;
    private Coroutine _markerUpdateCoroutine;
    private List<GameObject> _markers = new List<GameObject>();
    public List<GameObject> GetMarkers()
    {
        return _markers;
    }

    private void Awake()
    {
        // Singleton設定
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 最初のマーカー設置
    /// </summary>
    public void StartPlacingMarkers(Vector3 mousePosition)
    {
        if (_currentMarker == null)
        {
            // 新しいLineRendererを作成
            GameObject lineObj = new GameObject($"Line_{_lines.Count}");
            lineObj.transform.parent = transform;
            _currentLineRenderer = lineObj.AddComponent<LineRenderer>();

            // LineRendererの設定
            _currentLineRenderer.material = _lineMaterial;
            _currentLineRenderer.startWidth = 0.1f;
            _currentLineRenderer.endWidth = 0.1f;
            _currentLineRenderer.startColor = Color.white;
            _currentLineRenderer.endColor = Color.white;
            _currentLineRenderer.positionCount = 1;
            _currentLineRenderer.SetPosition(0, mousePosition);

            _lines.Add(_currentLineRenderer);

            // 最初のマーカー設置
            _currentMarker = Instantiate(_makerPrefab, mousePosition, Quaternion.identity);
            _markers.Add(_currentMarker);
            _currentMarkerPosition = _currentMarker.transform.position;

            _markerUpdateCoroutine = StartCoroutine(MarkerUpdate());
        }
    }

    private IEnumerator MarkerUpdate()
    {
        while (true)
        {
            float distance = Vector3.Distance(_mouseCollManager.MousePosition, _currentMarkerPosition);

            if (distance >= _makerDistance)
            {
                Debug.Log(distance);

                // 新しいマーカー設置
                _currentMarker = Instantiate(_makerPrefab, _mouseCollManager.MousePosition, Quaternion.identity);
                _markers.Add(_currentMarker);
                _currentMarkerPosition = _currentMarker.transform.position;

                // LineRendererに点を追加
                _currentLineRenderer.positionCount++;
                _currentLineRenderer.SetPosition(_currentLineRenderer.positionCount - 1, _currentMarkerPosition);
            }

            yield return null;
        }
    }

    public void StopPlacingMarkers()
    {
        if (_markerUpdateCoroutine != null)
        {
            // 最後のマーカー設置
            _currentMarker = Instantiate(_makerPrefab, _mouseCollManager.MousePosition, Quaternion.identity);
            _markers.Add(_currentMarker);
            _currentMarkerPosition = _currentMarker.transform.position;

            // LineRendererに最後の点を追加
            _currentLineRenderer.positionCount++;
            _currentLineRenderer.SetPosition(_currentLineRenderer.positionCount - 1, _currentMarkerPosition);

            StopCoroutine(_markerUpdateCoroutine);
            _markerUpdateCoroutine = null;
        }

        _currentMarker = null;
        _currentLineRenderer = null;
    }

    /// <summary>
    /// 全ての線を削除
    /// </summary>
    public void ClearAllLines()
    {
        foreach (var line in _lines)
        {
            if (line != null)
            {
                Destroy(line.gameObject);
            }
        }
        _lines.Clear();
    }

    /// <summary>
    /// 最後に描いた線を削除
    /// </summary>
    public void UndoLastLine()
    {
        if (_lines.Count > 0)
        {
            LineRenderer lastLine = _lines[_lines.Count - 1];
            _lines.RemoveAt(_lines.Count - 1);
            Destroy(lastLine.gameObject);
        }
    }
}