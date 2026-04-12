using UnityEngine;
using UnityEngine.InputSystem;

public class PaladinActionController : MonoBehaviour
{
    InputAction slashAction;
    InputAction comboAction;
    Animator anim;
    [SerializeField] GameObject slashEffectPrefab;
    [SerializeField] Transform slashEffectParent;
    GameObject slashEffect;
    public bool canInput = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slashAction = GetComponent<PlayerInput>().actions["Slash"];
        comboAction = GetComponent<PlayerInput>().actions["Combo"];
        anim = GetComponent<Animator>();
    }

    public void SlashEffectOn()
    {
        slashEffect = Instantiate(slashEffectPrefab, slashEffectParent);
    }

    public void SlashEffectOff()
    {
        Destroy(slashEffect);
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
