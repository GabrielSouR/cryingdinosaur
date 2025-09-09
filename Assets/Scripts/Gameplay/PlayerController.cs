using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Animator))]

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 8f;

    [Header("VFX")]
    [SerializeField] private GameObject explosionPrefab; // arraste P_Explosion aqui

    [Header("Tags")]
    [SerializeField] private string starTag = "Star";
    [SerializeField] private string meteorTag = "Meteor";
    [SerializeField] private GameObject extinctLabel; 

    private float xMin, xMax;
    private SpriteRenderer sr;
    private Animator anim;
    private Camera cam;

    // hashes e flags para detectar parâmetros existentes
    private readonly int isRunningHash = Animator.StringToHash("isRunning");
    private readonly int speedHash = Animator.StringToHash("Speed");
    private bool hasIsRunning, hasSpeed;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        cam = Camera.main;

        if (!cam) { Debug.LogError("Main Camera não encontrada."); enabled = false; return; }

        // Descobre quais parâmetros existem no Animator
        foreach (var p in anim.parameters)
        {
            if (p.nameHash == isRunningHash) hasIsRunning = true;
            if (p.nameHash == speedHash)     hasSpeed     = true;
        }
    }

    void Start() => RecalcBounds();

    private void RecalcBounds()
    {
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        float halfPlayer = sr.bounds.extents.x;

        Vector3 camPos = cam.transform.position;
        xMin = camPos.x - halfW + halfPlayer;
        xMax = camPos.x + halfW - halfPlayer;
    }

    void Update()
    {
        float input = Input.GetAxisRaw("Horizontal");

        // vira sprite
        if (Mathf.Abs(input) > 0.01f) sr.flipX = input < 0f;

        // move e clampa
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + input * speed * Time.deltaTime, xMin, xMax);
        transform.position = pos;

        // dirige animação (compatível com ambos os jeitos)
        float speedVal = Mathf.Abs(input);
        if (hasIsRunning) anim.SetBool(isRunningHash, speedVal > 0.01f);
        if (hasSpeed)     anim.SetFloat(speedHash,   speedVal);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(starTag))
        {
            Destroy(other.gameObject); // TODO: add score
            return;
        }

        if (other.CompareTag(meteorTag))
        {
            Vector3 hitPoint = other.ClosestPoint(transform.position);

            if (explosionPrefab != null)
            {
                var go = Instantiate(explosionPrefab, hitPoint, Quaternion.identity);

                // Garantias para a animação tocar do início e mesmo pausado
                var a = go.GetComponent<Animator>();
                if (a)
                {
                    a.updateMode = AnimatorUpdateMode.UnscaledTime;
                    a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    // Reinicia no frame 0 do estado default
                    var st = a.GetCurrentAnimatorStateInfo(0);
                    a.Play(st.shortNameHash, 0, 0f);
                }
                else
                {
                    Debug.LogError("Explosion prefab sem Animator!");
                }
            }
            else
            {
                Debug.LogWarning("Explosion prefab não atribuído.");
            }

            GameOver();
        }
    }

    private void GameOver()
        {
            if (extinctLabel) extinctLabel.SetActive(true);
                Time.timeScale = 0f;
                Debug.Log("Você foi extinto!");
        }
}
