using UnityEngine;
using UnityEngine.EventSystems;

public class TileMovement : MonoBehaviour
{
    public Tile tile { get; private set; }
    private Vector3 mOffset = new Vector3(0.0f, 0.0f, 0.0f);

    private Vector3 GetCorrectPosition()
    {
        return new Vector3(tile.xIndex * mOffset.x, tile.yIndex * 100f, 0f);
    }

    private void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        mOffset = transform.position - Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0.0f));
    }

    private void OnMouseDrag()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        Vector3 curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0.0f);
        Vector3 curPosition = Camera.main.ScreenToWorldPoint(curScreenPoint) + mOffset;
        transform.position = curPosition;
    }

    private void OnMouseUp()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        float dist = (transform.position - GetCorrectPosition()).magnitude;
        if (dist < 50f)
        {
            transform.position = GetCorrectPosition();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
