using UnityEngine;
using UnityEngine.InputSystem;

public class MouseCollManager : MonoBehaviour
{
    private Collider2D _collider2D;
    private LineRenderer _lineRenderer;

    private void Start()
    {
        _collider2D = this.gameObject.GetComponent<Collider2D>();
        _collider2D.enabled = false;

        _lineRenderer = this.gameObject.GetComponent<LineRenderer>();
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
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        worldPosition.z = 0f;

        this.gameObject.transform.position = worldPosition;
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
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (_collider2D.enabled == true)
            {
                _collider2D.enabled = false;
            }
        }
    }
}
