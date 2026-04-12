using UnityEngine;
using UnityEngine.InputSystem;

public class PaladinActionController : MonoBehaviour
{
    InputAction slashAction;
    InputAction comboAction;
    Animator anim;
    public bool canInput = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slashAction = GetComponent<PlayerInput>().actions["Slash"];
        comboAction = GetComponent<PlayerInput>().actions["Combo"];
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (slashAction.triggered && canInput)
        {
            anim.SetTrigger("Slash");
        }
        else if (comboAction.triggered && canInput)
        {
            anim.SetTrigger("Combo");
        }
    }
}
