using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterController cc;
    public float moveSpeed;
    public float jumpSpeed;
    private float horizontalMove, verticalMove;
    private Vector3 dir;//¿ØÖÆ·½Ïò

    public float gravity;
    private Vector3 velocity;

    public Transform groundCheck;
    public float checkRadius;
    public LayerMask groundLayer;
    public bool isGround;

    public GameObject myBag;
    bool isOpen;
    private void Start()
    {
        cc = GetComponent<CharacterController>();
    }
    private void Update()
    {
        OpenMyBag();
        isGround=Physics.CheckSphere(groundCheck.position, checkRadius,groundLayer);
        if(isGround&&velocity.y < 0)
        {
            velocity.y = -2f;
        }
        horizontalMove = Input.GetAxis("Horizontal")*moveSpeed;
        verticalMove = Input.GetAxis("Vertical")*moveSpeed;

        dir=transform.forward*verticalMove+transform.right*horizontalMove;
        cc.Move(dir * Time.deltaTime);

        if (Input.GetButtonDown("Jump")&&isGround)
        {
            velocity.y = jumpSpeed;
        }

        velocity.y-=gravity*Time.deltaTime;
        cc.Move(velocity * Time.deltaTime);
    }

    void OpenMyBag()
    {
        if(Input.GetKeyDown(KeyCode.O)) 
        {
            /*isOpen = !isOpen;
            myBag.SetActive(isOpen);*/

            InventoryManager.Instance?.ToggleInventory();
        }
    }
}
