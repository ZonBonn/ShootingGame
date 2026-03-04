using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Window_Pointer : MonoBehaviour
{
    [SerializeField] private Camera uiCamera;
    [SerializeField] Sprite crossSprite;
    [SerializeField] Sprite arrowSprite;
    [SerializeField] Sprite itemSprite;

    private List<Pointer> pointerList;

    void Awake()
    {
        pointerList = new List<Pointer>();
    }

    void Update()
    {
        foreach (Pointer eachPointer in pointerList)
        {
            eachPointer.Update();
        }
    }

    public Pointer createNewPointer(Vector3 targetPosition, Color crossColor, Color arrowColor, Sprite customCrossSprite = null, Sprite customArrowSprite = null, Sprite itemSprite = null)
    {
        GameObject newPointerGameObject = Instantiate(this.gameObject.transform.Find("Template_Pointer").gameObject); // sinh từ cái mẫu có sẵn (đang bị ẩn)
        newPointerGameObject.transform.SetParent(this.gameObject.transform, false);
        newPointerGameObject.SetActive(true);

        GameObject newItemPointerGameObject = newPointerGameObject.transform.Find("Target_Item").gameObject;

        Sprite finalCrossSprite;
        Sprite finalArrowSprite;
        
        if (customCrossSprite != null)
            finalCrossSprite = customCrossSprite;
        else
            finalCrossSprite = crossSprite;

        if (customArrowSprite != null)
            finalArrowSprite = customArrowSprite;
        else
            finalArrowSprite = arrowSprite;

        Pointer newPointer = new Pointer(targetPosition, newPointerGameObject, uiCamera, crossColor, arrowColor, finalCrossSprite, finalArrowSprite, itemSprite, this);
        
        pointerList.Add(newPointer);
        return newPointer;
    }

    public void RemovePointer(Pointer pointer)
    {
        if (pointer != null)
        {
            pointerList.Remove(pointer);
            pointer.DestroyYourSelf();
        }
            
    }

    public class Pointer // tạo riêng ra class để sử dụng với nhiều pointer chỉ nhiều đồ 
    {
        private bool isDestroy = false;

        private Vector3 targetPosition;
        private GameObject newPointerGameObject;

        private Camera uiCamera;
        private Sprite crossSprite;
        private Sprite arrowSprite;
        private Sprite itemSprite;
        private Color crossColor;
        private Color arrowColor;

        private RectTransform rectPointerTransform;
        private UnityEngine.UI.Image pointerImageVisual;

        private GameObject itemTargetGameObject;
        private UnityEngine.UI.Image itemImageVisual;

        private Window_Pointer window_Pointer;

        public Pointer(Vector3 targetPosition, GameObject newPointerGameObject, Camera uiCamera, Color crossColor, Color arrowColor, Sprite crossSprite, Sprite arrowSprite, Sprite itemSprite, Window_Pointer window_Pointer)
        {
            this.targetPosition = targetPosition;
            this.newPointerGameObject = newPointerGameObject;

            this.uiCamera = uiCamera;
            this.crossSprite = crossSprite;
            this.arrowSprite = arrowSprite;
            this.itemSprite = itemSprite;

            this.crossColor = crossColor;
            this.arrowColor = arrowColor;

            rectPointerTransform = newPointerGameObject.GetComponent<RectTransform>();
            pointerImageVisual = this.newPointerGameObject.GetComponent<UnityEngine.UI.Image>();

            itemTargetGameObject = newPointerGameObject.transform.Find("Target_Item").gameObject;
            itemImageVisual = itemTargetGameObject.GetComponent<UnityEngine.UI.Image>();

            this.window_Pointer = window_Pointer;
        }

        public void Update()
        {
            if (isDestroy == true)
                return;

            float border = 100f;

            Vector3 targetScreenPosition = uiCamera.WorldToScreenPoint(targetPosition); // chuyển giá trị thế giới của target -> giá trị screen 
            bool isOffScreen = targetScreenPosition.x <= border || targetScreenPosition.x >= Screen.width - border || targetScreenPosition.y <= border
            || targetScreenPosition.y >= Screen.height - border;

            if (isOffScreen) // bên ngoài màn hình
            {
                RotatePointerTowardsTargetPosition();

                pointerImageVisual.sprite = arrowSprite;
                pointerImageVisual.color = arrowColor;
                pointerImageVisual.enabled = true; // ảnh mũi tên

                itemImageVisual.sprite = itemSprite;
                itemImageVisual.enabled = true; // ảnh vật phẩm
                itemTargetGameObject.transform.eulerAngles = Vector3.zero;

                Vector3 cappedTargetScreenPosition = targetScreenPosition;

                // giới hạn vị trí trỏ không cho ra ngoài màn hình
                cappedTargetScreenPosition.x = Mathf.Clamp(cappedTargetScreenPosition.x, border, Screen.width - border);
                cappedTargetScreenPosition.y = Mathf.Clamp(cappedTargetScreenPosition.y, border, Screen.height - border);

                Vector3 cappedTargetWorldPointPosition = uiCamera.ScreenToWorldPoint(cappedTargetScreenPosition); // sử dụng gán vị trí thật cho UI object

                rectPointerTransform.transform.position = cappedTargetWorldPointPosition;
                rectPointerTransform.localPosition = new Vector3(rectPointerTransform.localPosition.x, rectPointerTransform.localPosition.y, 0f);


            }
            else // bên trong màn hình
            {
                Vector3 cappedTargetWorldPointPosition = uiCamera.ScreenToWorldPoint(targetScreenPosition);

                pointerImageVisual.sprite = itemSprite;
                pointerImageVisual.color = crossColor;
                pointerImageVisual.enabled = false;
                itemImageVisual.enabled = false;

                rectPointerTransform.transform.position = cappedTargetWorldPointPosition;
                rectPointerTransform.localPosition = new Vector3(rectPointerTransform.localPosition.x, rectPointerTransform.localPosition.y, 0f);

                rectPointerTransform.localEulerAngles = Vector3.zero;
            }
        }

        private void RotatePointerTowardsTargetPosition() // mũi tên luôn hướng về hướng trỏ về
        {
            Vector3 ToPosition = targetPosition;
            Vector3 FromPosition = uiCamera.transform.position;
            Vector3 directVector = ToPosition - FromPosition;
            float angle = GetAngleFromVector(directVector);
            rectPointerTransform.localEulerAngles = new Vector3(0f, 0f, angle);
        }

        private float GetAngleFromVector(Vector3 directVector) // hàm trả về một số với một vector hướng
        {
            directVector = directVector.normalized;
            float angle = Mathf.Atan2(directVector.y, directVector.x) * Mathf.Rad2Deg;
            if (angle < 0) // giá trị của hàm Atan2 có thể trả về giá trị -, + 360 để lấy giá trị dương (tương tự Abs)
                angle += 360;
            return angle;
        }

        public void DestroyYourSelf()
        {
            isDestroy = true;
            Destroy(newPointerGameObject);
        }

        public Window_Pointer get_WindowPointer()
        {
            return window_Pointer;
        }
    }
}
