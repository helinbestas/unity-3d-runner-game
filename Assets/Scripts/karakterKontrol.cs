using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine;

public class karakterKontrol : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] private Rigidbody rb;
    [SerializeField] float speed = 5f;
    [SerializeField] private float lateralSmoothSpeed = 10f;
    [SerializeField] private GameObject menuCanvas;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] private AudioSource effectSource,musicSource;
    [SerializeField] AudioClip coinClip, deathClip;

    private float[] xPosition = { 0f, -0.365f, -0.721f };
    private int cureentXpositionIndex = 1;
    private Vector3 targetPosition;

    public bool isAlive = true;

    public static float score = 0f; // ?? statik hale getiriyoruz

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        targetPosition = transform.position;

        // Skor ekranýný güncelle (sahne geçiþinden sonra)
        scoreText.text = "Score: " + score.ToString("f1");
    }

    void Update()
    {
        if (isAlive)
        {
            if (Input.GetKeyDown(KeyCode.A) && cureentXpositionIndex > 0)
            {
                score += Time.deltaTime;
                scoreText.text = "Score: " + score.ToString("f1");
                cureentXpositionIndex--;
                updateLateralPosition();
            }
            else if (Input.GetKeyDown(KeyCode.D) && cureentXpositionIndex < 2)
            {
                cureentXpositionIndex++;
                updateLateralPosition();
            }
        }
    }

    private void FixedUpdate()
    {
        if (isAlive)
        {
            Vector3 currentPosition = rb.position;

            float newX = Mathf.Lerp(currentPosition.x, targetPosition.x, Time.fixedDeltaTime * lateralSmoothSpeed);
            float newZ = currentPosition.z + speed * Time.fixedDeltaTime;

            Vector3 newPosition = new Vector3(newX, currentPosition.y, newZ);
            rb.MovePosition(newPosition);
        }
    }
    void updateLateralPosition()
    {
        targetPosition = new Vector3(xPosition[cureentXpositionIndex], transform.position.y, transform.position.z);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Car"))
        {
            isAlive = false;
            animator.SetBool("die", true);
            effectSource.clip = deathClip;
            effectSource.Play();
            musicSource.Stop();
            menuCanvas.SetActive(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("coin"))
        {
            score += 5;
            effectSource.clip = coinClip;
            effectSource.Play();
            Destroy(other.gameObject);

            if (score >= 40 && SceneManager.GetActiveScene().name == "game")
            {
                SceneManager.LoadScene("game1");
            }
        }
    }
}
