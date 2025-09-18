using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class KarakterHareket : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float hareketHizi = 5f;
    public float ziplamaGucu = 11f;

    private float yatayHareket;
    private bool yerdeMi;

    Rigidbody rb;
    Animator animator;

    [Header("Zemin Kontrolü")]
    public Transform ayakNoktasi;
    public float kontrolYaricapi = 0.2f;
    public LayerMask zeminKatmani;

    private DuvarZiplama duvarZiplama;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        duvarZiplama = GetComponent<DuvarZiplama>();

        rb.constraints = RigidbodyConstraints.FreezePositionZ |
                         RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;

        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        // Klavye için test (bilgisayarda çalışsın diye)
        yatayHareket = Input.GetAxis("Horizontal");

        if (Input.GetKeyUp(KeyCode.Space) && yerdeMi)
        {
            Ziplama();
        }
#else
        // Mobil kontrol
        yatayHareket = 0f;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began || touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
            {
                // Parmağın ekrandaki konumuna göre sağ/sol
                if (touch.position.x < Screen.width / 2)
                    yatayHareket = -1f; // sola
                else
                    yatayHareket = 1f;  // sağa
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                // Parmağı çekti → zıpla
                if (yerdeMi)
                    Ziplama();
            }
        }
#endif

        // Karakter yönü
        if (yatayHareket > 0) transform.rotation = Quaternion.Euler(0, 90, 0);
        else if (yatayHareket < 0) transform.rotation = Quaternion.Euler(0, -90, 0);

        animator.SetBool("Yurume", Mathf.Abs(yatayHareket) > 0f);

        // Zemin kontrolü
        yerdeMi = Physics.CheckSphere(ayakNoktasi.position, kontrolYaricapi, zeminKatmani);

        if (yerdeMi == true)
        {
            animator.SetBool("Ziplama", false);
            duvarZiplama.ZemineDegdi(); // Combo sıfırla
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector3(yatayHareket * hareketHizi, rb.velocity.y, 0f);
    }

    void Ziplama()
    {
        rb.velocity = new Vector3(rb.velocity.x, ziplamaGucu, rb.velocity.z);
        animator.SetBool("Ziplama", true);
    }

    void LateUpdate()
    {
        Vector3 pos = transform.position;
        pos.z = 0f;
        transform.position = pos;
    }

    void OnDrawGizmosSelected()
    {
        if (ayakNoktasi == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(ayakNoktasi.position, kontrolYaricapi);
    }
}
