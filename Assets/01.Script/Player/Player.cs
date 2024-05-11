using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//script made by ryan soohoo :-)
public class Player : MonoBehaviour
{
    [SerializeField] private Rigidbody rigidBody;
    [SerializeField] private Transform model;
    [SerializeField] private Animator anim;
    [SerializeField] private float speed = 5;
    [SerializeField] private float turnSpeed = 360;
    [SerializeField] private Vector3 dirToMouse;

    private Vector3 raw_input;
    private Vector3 calculated_input;
    private Vector3 world_input;

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        GatherInput();
        Look();
        world_input = model.transform.InverseTransformDirection(calculated_input.ToIso()).normalized * 2f;
        anim.SetFloat("x", world_input.x);
        anim.SetFloat("y", world_input.z);

        //dirToMouse = (Aim()-transform.position).normalized;
        //anim.SetFloat("aim_y", dirToMouse.z);
        //anim.SetFloat("aim_x", dirToMouse.x);
        //Debug.DrawRay(transform.position, dirToMouse);  
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void GatherInput()
    {
        raw_input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        calculated_input = Vector3.Lerp(raw_input, calculated_input, 8 * Time.deltaTime);
    }

    private void Move()
    {
        rigidBody.MovePosition(transform.position + raw_input.ToIso() * raw_input.normalized.magnitude * speed * Time.deltaTime);
    }
    private void Look()
    {
        if (raw_input == Vector3.zero) return;

        Quaternion rot = Quaternion.LookRotation(raw_input.ToIso(), Vector3.up);
        model.rotation = Quaternion.RotateTowards(model.rotation, rot, turnSpeed * Time.deltaTime);
    }
}

//credit for helper: https://gist.github.com/Matthew-J-Spencer/32b69cfc71446a9af0d697be2cee585d
public static class Helpers
{
    private static Matrix4x4 _isoMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, 45, 0));
    public static Vector3 ToIso(this Vector3 input) => _isoMatrix.MultiplyPoint3x4(input);
}