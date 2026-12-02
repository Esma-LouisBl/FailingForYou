using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

using Gyroscope = UnityEngine.InputSystem.Gyroscope;
public class PhysicUI : Sabotage
{
    [SerializeField]
    private List<Rigidbody2D> _rigidbodies;
    [SerializeField]
    private List<Collider2D> _colliders;
    [SerializeField]
    private List<RectTransform> _rectTransforms;
    
    private List<Vector3> _originalPositions = new List<Vector3>();
    private List<Quaternion> _originalRotations = new List<Quaternion>();

    private bool _sabotageActive = false;
    
    //TEST
    [SerializeField] private TextMeshProUGUI _x, _y, _z;

    private void Start()
    {
        if (SystemInfo.deviceType == DeviceType.Handheld)
        {
            InputSystem.EnableDevice(GravitySensor.current);
        }
    }

    private void Update()
    {
        if (_sabotageActive)
        {
            Physics2D.gravity = new Vector2(GravitySensor.current.gravity.ReadValue().x*4, GravitySensor.current.gravity.ReadValue().y*4);
        }
    }

    public override void ApplySabotage()
    {
        Initialize();
        // StartCoroutine(JustToSeeIfItWorks());
    }

    private void Initialize()
    {
        _sabotageActive = true;
        foreach (var trfrm in _rectTransforms)
        {
            _originalPositions.Add(trfrm.localPosition);
            _originalRotations.Add(trfrm.rotation);
        }
        foreach (var rb in _rigidbodies)
        {
            rb.gravityScale *=1.5f;
            rb.simulated = true;
        }
        foreach (var col in _colliders)
        {
            col.enabled = true;
        }
    }

    private IEnumerator JustToSeeIfItWorks()
    {
        yield return new WaitForSeconds(5f);
        Physics2D.gravity = Vector2.up;
        yield return new WaitForSeconds(5f);
        Physics2D.gravity = Vector2.down;
        yield return new WaitForSeconds(5f);
        Physics2D.gravity = Vector2.left;
        yield return new WaitForSeconds(5f);
        Physics2D.gravity = Vector2.right;
        EndSabotage();
    }

    private void EndSabotage()
    {
        _sabotageActive = false;
        foreach (var rb in _rigidbodies)
        {
            rb.simulated = false;
        }
        foreach (var col in _colliders)
        {
            col.enabled = false;
        }

        for (int i = 0; i < _rectTransforms.Count; i++)
        {
            _rectTransforms[i].SetLocalPositionAndRotation(_originalPositions[i], _originalRotations[i]);
        }
    }
}
