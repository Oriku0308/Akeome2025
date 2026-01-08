using DG.Tweening;
using UnityEngine;

public class StarManager : MonoBehaviour
{
    private LineRendererManager _lineRendererManager;

    private GameObject _nearMarker;

    private void Start()
    {
        _lineRendererManager = LineRendererManager.Instance;

    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            transform.localScale = Vector3.one * 0.1f;

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            Material mat = new Material(sr.material);
            sr.material = mat;
            mat.color = new Color(2f, 2f, 1f, 1f);
            _nearMarker = NearMarkerSearch();

            transform.DOMove(_nearMarker.transform.position, 0.5f);
        }
    }

    private GameObject NearMarkerSearch()
    {
        GameObject nearObj = null;
        float minDistance = float.MaxValue;
        var _markers = _lineRendererManager.GetMarkers();

        foreach (var lineMarkers in _markers)
        {
            if (lineMarkers == null) continue;

            float distance = Vector3.Distance(transform.position, lineMarkers.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearObj = lineMarkers;
            }
        }

        return nearObj;
    }
}
