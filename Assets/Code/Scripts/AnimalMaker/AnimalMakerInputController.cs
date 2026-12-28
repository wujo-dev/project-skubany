using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class AnimalMakerInputController : AInputController
{
    [SerializeField] private string placeObject;
    [SerializeField] private string rotateTrigger;
    [SerializeField] private string rotateDelta;
    [SerializeField] private string scroll;
    [SerializeField] private string modifyRotation;

    private bool _rotating;
    private bool _modyfingRotation;
    private bool _active;

    public UnityEvent OnStartAction;
    public UnityEvent OnEndAction;
    public UnityEvent<Vector2> OnRotate;
    public UnityEvent<float> OnScroll;
    public UnityEvent<float> OnRotationModified;
    public UnityEvent<bool> OnToggleInput;

    
    protected override void EnableInputActions()
    {
        _active = true;
        
        RegisterInputAction(placeObject, _ => OnStartAction.Invoke(), _ => OnEndAction.Invoke());
        RegisterInputAction(rotateTrigger, _ => _rotating = true, _ => _rotating = false);
        RegisterInputAction(modifyRotation, _ => _modyfingRotation = true, _ => _modyfingRotation = false);
    }

    private void Update()
    {
        if(EventSystem.current.IsPointerOverGameObject())
        {
            if(_active)
            {
                _active = false;
                DisableInput();
                OnToggleInput.Invoke(false);
            }
        }
        else if(!_active)
        {
            _active = true;
            EnableInput();
            OnToggleInput.Invoke(true);
        }

        if (_rotating)
        {
            var value = Map[rotateDelta].ReadValue<Vector2>();

            OnRotate.Invoke(value);
        }

        OnScroll.Invoke(Map[scroll].ReadValue<Vector2>().y);

        if(_modyfingRotation)
        {
            var value = Map[modifyRotation].ReadValue<float>();

            OnRotationModified.Invoke(value);
        }
    }
}
