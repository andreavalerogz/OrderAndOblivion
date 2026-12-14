using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class S_TargetMarker : MonoBehaviour
{
    public static S_TargetMarker instance;

    private void Awake()
    {
        instance = this;
    }

    public Transform target;
    [SerializeField] private Camera cam;
    [SerializeField] private float sideMargins = 20f;

    Vector2 pos;
    [SerializeField] private Image arrowImage;

    private void Update()
    {
        if (target == null) return;

        //x, y target, z is negative if its in the players back
        Vector3 targetScreenPoint = cam.WorldToScreenPoint(target.position);
        Vector2 XYPos = new Vector2(targetScreenPoint.x, targetScreenPoint.y);

        //center of the camera
        Vector2 center = new Vector2(Screen.width, Screen.height) * 0.5f;

        pos = XYPos;
        //its on players back
        if (targetScreenPoint.z < 0)
        {
            pos = center - (XYPos - center); // get the position regarding the center
        }

        // the target isnt on players back and its on the screen res (width x heightt)
        bool onScreen = targetScreenPoint.z > 0f && pos.x > sideMargins && pos.x < Screen.width - sideMargins
            && pos.y > sideMargins && pos.y < Screen.height - sideMargins;


        if (onScreen)
        {
            // hide 
            arrowImage.enabled = false;
        }
        else 
        {
            arrowImage.enabled = true; //show

            Vector2 dir = pos - center;
            if (dir.sqrMagnitude < 1f) dir = Vector2.down;// its on plaers bck -> goes downn

            // so it has margins and isnt uglllyy
            //pos.x = Mathf.Clamp(pos.x, sideMargins, Screen.width - sideMargins);
            //pos.y = Mathf.Clamp(pos.y, sideMargins, Screen.height - sideMargins);

            float scaleX = Mathf.Abs(dir.x) > 0.001f ? (center.x - sideMargins) / Mathf.Abs(dir.x) : float.MaxValue;
            float scaleY = Mathf.Abs(dir.y) > 0.001f ? (center.y - sideMargins) / Mathf.Abs(dir.y) : float.MaxValue;
            transform.position = center + dir * Mathf.Min(scaleX, scaleY);
            //transform.position = pos;

            //rotation
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg; // i searched for this because no clue on how to make it rotate
            transform.rotation = Quaternion.Euler(0f, 0f, angle - 90); 
        }

    }
}
