using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float velocidad = 5f;
    public float avanceAutomatico = 3f;
    public float salto = 5f;
    public float dificultad = 1f;

    private Rigidbody rb;
    private bool gameOver = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (gameOver) return; // DETIENE TODO

        float x = Input.GetAxis("Horizontal");

        Vector3 movimiento = new Vector3(
            x * velocidad,
            rb.linearVelocity.y,
            avanceAutomatico * dificultad
        );

        rb.linearVelocity = movimiento;
    }

    void Update()
    {
        if (gameOver) return;

        dificultad += Time.deltaTime * 0.1f;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * salto, ForceMode.Impulse);
        }

        //  Detecta si se cae
        if (transform.position.y < -5)
        {
            GameOver();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstaculo"))
        {
            GameOver();
        }
    }

    void GameOver()
    {
        gameOver = true;

        rb.linearVelocity = Vector3.zero; // detiene movimiento

        FindObjectOfType<ScoreManager>().GameOver();

        Time.timeScale = 0f;
    }
}
