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
    
    //TEST
    [SerializeField] private TextMeshProUGUI _x, _y, _z;

    private void Start()
    {
        InputSystem.EnableDevice(Gyroscope.current);
        InputSystem.EnableDevice(Accelerometer.current);
        InputSystem.EnableDevice(AttitudeSensor.current);
        InputSystem.EnableDevice(GravitySensor.current);
        // if (UnityEngine.InputSystem.Gyroscope.current != null)
        // {
        //     InputSystem.EnableDevice(UnityEngine.InputSystem.Gyroscope.current);
        // }
        // if (AttitudeSensor.current != null)
        // {
        //     InputSystem.EnableDevice(AttitudeSensor.current);
        // }
    }

    private void Update()
    {
        Physics2D.gravity = new Vector2(GravitySensor.current.gravity.ReadValue().x*4, GravitySensor.current.gravity.ReadValue().y*4);
        // Vector3 angularVelocity = Gyroscope.current.angularVelocity.ReadValue();
        // Vector3 acceleration = Accelerometer.current.acceleration.ReadValue();
        // Vector3 attitude = AttitudeSensor.current.attitude.ReadValue().eulerAngles; // ReadValue() returns a Quaternion
        // Vector3 gravity = GravitySensor.current.gravity.ReadValue();
        //
        // _x.text = $"Angular Velocity\nX={angularVelocity.x:#0.00} Y={angularVelocity.y:#0.00} Z={angularVelocity.z:#0.00}\n\n" +
        //             $"Acceleration\nX={acceleration.x:#0.00} Y={acceleration.y:#0.00} Z={acceleration.z:#0.00}\n\n" +
        //             $"Attitude\nX={attitude.x:#0.00} Y={attitude.y:#0.00} Z={attitude.z:#0.00}\n\n" +
        //             $"Gravity\nX={gravity.x:#0.00} Y={gravity.y:#0.00} Z={gravity.z:#0.00}";
        //gravity y negatif : tel vers moi donc positif tel en stoppie
        //gravity x negatif : tel vers la gauche
    }

    public override void ApplySabotage()
    {
        Initialize();
        // StartCoroutine(JustToSeeIfItWorks());
    }

    private void Initialize()
    {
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
