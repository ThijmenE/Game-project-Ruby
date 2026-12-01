using UnityEngine;
using UnityEngine.UIElements;

public class DragMove : MonoBehaviour //REWRITE THIS SCRIPT LATER, ALL AI
{
    private VisualElement viewport;
    private VisualElement wrapper;
    private PickingMode originalPickingMode;
    private Vector2 contentOffset;
    private Vector2 lastPointerPosition;
    private int activePointerId = -1;
    private bool wrapperCentered;

    private void OnEnable()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null)
        {
            Debug.LogError($"{nameof(DragMove)} requires a {nameof(UIDocument)} on the same GameObject.", this);
            enabled = false;
            return;
        }

        viewport = uiDocument.rootVisualElement;
        wrapper = viewport.Q<VisualElement>("Wrapper");
        if (wrapper == null)
        {
            Debug.LogError($"{nameof(DragMove)} requires a VisualElement named Wrapper in the UIDocument.", this);
            enabled = false;
            return;
        }

        originalPickingMode = viewport.pickingMode;
        viewport.pickingMode = PickingMode.Position;
        viewport.RegisterCallback<GeometryChangedEvent>(OnViewportGeometryChanged);
        viewport.RegisterCallback<PointerDownEvent>(OnPointerDown);
        viewport.RegisterCallback<PointerMoveEvent>(OnPointerMove);
        viewport.RegisterCallback<PointerUpEvent>(OnPointerUp);
        viewport.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
    }

    private void OnDisable()
    {
        if (viewport == null)
        {
            return;
        }

        viewport.UnregisterCallback<GeometryChangedEvent>(OnViewportGeometryChanged);
        viewport.UnregisterCallback<PointerDownEvent>(OnPointerDown);
        viewport.UnregisterCallback<PointerMoveEvent>(OnPointerMove);
        viewport.UnregisterCallback<PointerUpEvent>(OnPointerUp);
        viewport.UnregisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
        viewport.pickingMode = originalPickingMode;

        if (activePointerId >= 0 && viewport.HasPointerCapture(activePointerId))
        {
            viewport.ReleasePointer(activePointerId);
        }

        activePointerId = -1;
    }

    private void OnViewportGeometryChanged(GeometryChangedEvent evt)
    {
        if (wrapperCentered || viewport.contentRect.width <= 0 || viewport.contentRect.height <= 0)
        {
            return;
        }

        float wrapperWidth = wrapper.resolvedStyle.width;
        float wrapperHeight = wrapper.resolvedStyle.height;
        if (wrapperWidth <= 0 || wrapperHeight <= 0)
        {
            return;
        }

        wrapper.style.left = (viewport.contentRect.width - wrapperWidth) / 2;
        wrapper.style.top = (viewport.contentRect.height - wrapperHeight) / 2;
        wrapperCentered = true;
    }

    private void OnPointerDown(PointerDownEvent evt)
    {
        if (evt.button != 0 || IsInsideButton(evt.target as VisualElement))
        {
            return;
        }

        activePointerId = evt.pointerId;
        lastPointerPosition = new Vector2(evt.position.x, evt.position.y);
        viewport.CapturePointer(activePointerId);
    }

    private void OnPointerMove(PointerMoveEvent evt)
    {
        if (evt.pointerId != activePointerId)
        {
            return;
        }

        Vector2 pointerPosition = new Vector2(evt.position.x, evt.position.y);
        Vector2 delta = pointerPosition - lastPointerPosition;
        contentOffset += delta;
        Translate translation = new Translate(
            new Length(contentOffset.x, LengthUnit.Pixel),
            new Length(contentOffset.y, LengthUnit.Pixel),
            0);
        foreach (VisualElement child in viewport.Children())
        {
            child.style.translate = translation;
        }

        lastPointerPosition = pointerPosition;
    }

    private void OnPointerUp(PointerUpEvent evt)
    {
        if (evt.pointerId != activePointerId)
        {
            return;
        }

        int pointerId = activePointerId;
        activePointerId = -1;
        viewport.ReleasePointer(pointerId);
    }

    private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
    {
        if (evt.pointerId == activePointerId)
        {
            activePointerId = -1;
        }
    }

    private bool IsInsideButton(VisualElement element)
    {
        while (element != null && element != viewport)
        {
            if (element is Button)
            {
                return true;
            }

            element = element.parent;
        }

        return false;
    }
}
