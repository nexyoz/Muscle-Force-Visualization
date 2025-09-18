using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("目标对象")]
    [Tooltip("摄像机将围绕此目标进行旋转和缩放。请将您的肌肉模型等核心对象拖拽到此处。")]
    [SerializeField] private Transform target;

    [Header("控制模式")]
    [Tooltip("按住此鼠标按键进行平移。0=左键, 1=右键, 2=中键。")]
    [SerializeField] private int panMouseButton = 2;
    [Tooltip("按住此鼠标按键进行旋转。0=左键, 1=右键, 2=中键。")]
    [SerializeField] private int rotateMouseButton = 1;

    [Header("旋转设置")]
    [Tooltip("摄像机围绕目标旋转的速度。")]
    [SerializeField] private float rotationSpeed = 200f;
    [Tooltip("限制摄像机垂直旋转的最小角度（防止看穿地面）。")]
    [SerializeField] private float minVerticalAngle = 5f;
    [Tooltip("限制摄像机垂直旋转的最大角度（防止翻转）。")]
    [SerializeField] private float maxVerticalAngle = 85f;

    [Header("平移设置")]
    [Tooltip("摄像机在场景中平移的速度。")]
    [SerializeField] private float panSpeed = 5f;

    [Header("缩放设置")]
    [Tooltip("摄像机滚轮缩放的速度。")]
    [SerializeField] private float zoomSpeed = 50f;
    [Tooltip("对于透视摄像机，摄像机离目标点的最小距离。")]
    [SerializeField] private float minDistance = 2f;
    [Tooltip("对于透视摄像机，摄像机离目标点的最大距离。")]
    [SerializeField] private float maxDistance = 50f;
    
    // 私有变量
    private Camera cam;
    private Vector3 lastPanPosition;
    private Vector3 targetPoint => target ? target.position : Vector3.zero;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate() // 使用 LateUpdate 可以防止相机抖动
    {
        // 如果没有目标，则不执行任何操作
        if (target == null)
        {
            Debug.LogWarning("CameraController: 未指定目标对象，旋转和缩放功能将无法正常工作。");
            return;
        }

        HandleRotation();
        HandlePan();
        HandleZoom();
    }

    private void HandleRotation()
    {
        if (Input.GetMouseButton(rotateMouseButton))
        {
            // 获取鼠标移动增量
            float mouseX = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;

            // 水平旋转：围绕世界坐标的Y轴旋转
            transform.RotateAround(targetPoint, Vector3.up, mouseX);

            // 垂直旋转：围绕摄像机自身的X轴（右方向）旋转
            transform.RotateAround(targetPoint, transform.right, -mouseY);

            // 限制垂直角度，防止摄像机翻转
            Vector3 currentEulerAngles = transform.eulerAngles;
            currentEulerAngles.x = ClampAngle(currentEulerAngles.x, minVerticalAngle, maxVerticalAngle);
            
            // 保持Z轴旋转为0，防止摄像机歪斜
            currentEulerAngles.z = 0; 
            
            transform.eulerAngles = currentEulerAngles;
        }
    }

    private void HandlePan()
    {
        if (Input.GetMouseButtonDown(panMouseButton))
        {
            lastPanPosition = Input.mousePosition;
        }

        if (Input.GetMouseButton(panMouseButton))
        {
            Vector3 delta = Input.mousePosition - lastPanPosition;
            
            // 将屏幕空间的移动转换为世界空间的移动
            Vector3 panMovement = (transform.right * -delta.x + transform.up * -delta.y) * panSpeed * 0.01f;
            
            // 同时移动摄像机和目标点，实现场景拖拽效果
            transform.position += panMovement;
            //target.position += panMovement;

            lastPanPosition = Input.mousePosition;
        }
    }

    private void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0.0f)
        {
            // 获取当前摄像机到目标的向量
            Vector3 direction = transform.position - targetPoint;
            float distance = direction.magnitude;

            // 根据滚动方向调整距离
            distance -= scroll * zoomSpeed * Time.deltaTime;
            
            // 限制最小和最大距离
            distance = Mathf.Clamp(distance, minDistance, maxDistance);

            // 根据新的距离重新计算摄像机位置
            transform.position = targetPoint + direction.normalized * distance;
        }
    }

    // 辅助函数，用于将角度限制在-360到+360之间，并处理翻转
    private float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360F) angle += 360F;
        if (angle > 360F) angle -= 360F;
        // 将角度转换到 0-360 范围（如果需要）或 -180 到 180 范围
        if (angle > 180F) angle -= 360F;

        return Mathf.Clamp(angle, min, max);
    }
}