using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class KarakterKontrol : MonoBehaviour
{
    [SerializeField] private CharacterController controller;
    [field: SerializeField] public Transform kamera { get; set; }
    EtkilesimScript etkilesim;
    [SerializeField] private float hiz = 4f;
    [SerializeField] private float mouseHassasiyeti = 0.1f;
    [SerializeField] private float yerCekimi = -20f;
    public Animator animator;
    private float dikeyHiz;
    private float kameraAcisi;
    public Vector3 karakterTransform;
    public TextMeshProUGUI nisangah;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        etkilesim = FindAnyObjectByType<EtkilesimScript>();
    }

    void Update()
    {
        Hareket();
        KameraKontrol();
    }
    private void Hareket()
    {
        bool Walking = false;
        bool Run = false;
        bool WalkBack = false;
        bool RightMove = false;
        bool LeftMove = false;
        bool RightStrafe = false;
        bool LeftStrafe = false;
        if (Keyboard.current != null)
        {
            Walking = Keyboard.current.wKey.isPressed;
            WalkBack = Keyboard.current.sKey.isPressed;
            RightMove = Keyboard.current.dKey.isPressed;
            LeftMove = Keyboard.current.aKey.isPressed;
            Run = Walking && Keyboard.current.leftShiftKey.isPressed;
            RightStrafe = Walking && RightMove && Keyboard.current.rightShiftKey.isPressed;
            LeftStrafe = Walking && LeftMove && Keyboard.current.rightShiftKey.isPressed;
        }
        if (animator != null)
        {
            animator.SetBool("Walking", Walking);
            animator.SetBool("WalkBack", WalkBack);
            animator.SetBool("Run", Run);
            animator.SetBool("RightMove", RightMove);
            animator.SetBool("LeftMove", LeftMove);
            animator.SetBool("RightStrafe", RightStrafe);
            animator.SetBool("LeftStrafe", LeftStrafe);
        }
        if (controller.isGrounded && dikeyHiz < 0)
            dikeyHiz = -2f;
        dikeyHiz += yerCekimi * Time.deltaTime;
        controller.Move(Vector3.up * dikeyHiz * Time.deltaTime);
    }
    private void OnAnimatorMove()
    {
        if (animator == null || controller == null) return;
        Vector3 hareket = animator.deltaPosition * hiz;
        hareket.y = 0f;
        controller.Move(hareket);
    }
    public void Isinlan(Vector3 hedef)
    {
        controller.enabled = false;
        transform.position = hedef;
        dikeyHiz = 0f;
        controller.enabled = true;
    }
    private void KameraKontrol()
    {
        Vector2 mouse = Mouse.current.delta.ReadValue() * mouseHassasiyeti;
        transform.Rotate(Vector3.up * mouse.x);
        kameraAcisi -= mouse.y;
        kameraAcisi = Mathf.Clamp(kameraAcisi, -60f, 60f);
        kamera.localRotation = Quaternion.Euler(kameraAcisi, 0f, 0f);
    }
}