using UnityEngine;
using UnityEngine.InputSystem;

public class PaladinActionController : MonoBehaviour
{
    InputAction slashAction;
    Animator anim;
    public bool canInput = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slashAction = GetComponent<PlayerInput>().actions["Slash"];
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (slashAction.triggered && canInput)
        {
            anim.SetTrigger("Slash");
        }
    }
}
