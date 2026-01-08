using UnityEngine;
using UnityEngine.InputSystem;

public class MouseCollManager : MonoBehaviour
{
    [SerializeField]
    private LineRendererManager _LineRendrerManager;

    private Collider2D _collider2D;
    private Vector3 _mousePosition;
    public Vector3 MousePosition => _mousePosition;

    private void Start()
    {
        _collider2D = GetComponent<Collider2D>();
        _collider2D.enabled = false;
    }

    private void Update()
    {
        MouseMove();
        MouseClickCheck();
    }

    /// <summary>
    /// マウスの位置が移動しているか確認、オブジェクトを移動
    /// 主にテスト用
    /// </summary>
    private void MouseMove()
    {
        _mousePosition = Mouse.current.position.ReadValue();
        _mousePosition = Camera.main.ScreenToWorldPoint(_mousePosition);
        _mousePosition.z = 0f;

        this.gameObject.transform.position = _mousePosition;
    }

    /// <summary>
    /// 左をクリックしているか入力確認
    /// 主にテスト用
    /// </summary>
    private void MouseClickCheck()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (_collider2D.enabled == false)
            {
                _collider2D.enabled = true;
                _LineRendrerManager.StartPlacingMarkers(_mousePosition);
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (_collider2D.enabled == true)
            {
                _collider2D.enabled = false;
                _LineRendrerManager.StopPlacingMarkers();
            }
        }
    }
}
