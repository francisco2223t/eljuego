using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class LogicaPlayer : MonoBehaviour
{
    public float forwardSpeed = 8f;
    public float sideSpeed = 6f;
    public float jumpForce = 7f;
    public LayerMask groundMask = ~0;

    [Header("Derrota")]
    public GameObject pantallaPerdiste;      // opcional: si queda vacío, lo busca solo
    public string tagObstaculo = "Obstaculo";
    public bool perderPorChoqueFrontal = true;
    public float alturaMinima = -10f;

    private Rigidbody rb;
    private Animator animator;
    private Collider col;
    private bool isGrounded;
    private bool muerto;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        foreach (var c in GetComponents<Collider>())
            if (!(c is BoxCollider)) Destroy(c);
        col = GetComponent<BoxCollider>();

        animator.applyRootMotion = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        if (pantallaPerdiste == null) BuscarPantalla();
        if (pantallaPerdiste != null) pantallaPerdiste.SetActive(false);
    }

    void BuscarPantalla()
    {
        var todos = FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var t in todos)
        {
            if (t.GetComponentInParent<Canvas>(true) != null &&
                t.name.ToLower().Contains("perd"))
            {
                pantallaPerdiste = t.gameObject;
                return;
            }
        }
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (muerto)
        {
            if (kb.rKey.wasPressedThisFrame)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        if (transform.position.y < alturaMinima)
        {
            Perder();
            return;
        }

        CheckGround();

        float h = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) h = -1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) h = 1f;

        Vector3 v = rb.linearVelocity;
        v.x = h * sideSpeed;
        v.z = forwardSpeed;

        if (kb.spaceKey.wasPressedThisFrame && isGrounded)
            v.y = jumpForce;

        rb.linearVelocity = v;

        SetFloat("Speed", 1f);
        SetBool("IsGrounded", isGrounded);
    }

    void CheckGround()
    {
        Bounds b = col.bounds;
        Vector3 origin = new Vector3(b.center.x, b.min.y + 0.1f, b.center.z);
        isGrounded = Physics.Raycast(origin, Vector3.down, 0.25f, groundMask, QueryTriggerInteraction.Ignore);
    }

    void OnCollisionEnter(Collision c)
    {
        if (muerto) return;

        bool esObstaculo = c.gameObject.tag == tagObstaculo;
        bool choqueFrontal = perderPorChoqueFrontal && c.GetContact(0).normal.z < -0.5f;

        if (esObstaculo || choqueFrontal)
        {
            Debug.Log("Perdiste por chocar con: " + c.gameObject.name);
            Perder();
        }
    }

    void Perder()
    {
        muerto = true;
        rb.linearVelocity = Vector3.zero;
        SetFloat("Speed", 0f);
        if (pantallaPerdiste != null) pantallaPerdiste.SetActive(true);
    }

    void SetFloat(string name, float value)
    {
        if (HasParam(name)) animator.SetFloat(name, value);
    }

    void SetBool(string name, bool value)
    {
        if (HasParam(name)) animator.SetBool(name, value);
    }

    bool HasParam(string name)
    {
        foreach (var p in animator.parameters)
            if (p.name == name) return true;
        return false;
    }
}