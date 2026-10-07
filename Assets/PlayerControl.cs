using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    Rigidbody rb = null;
    float player_speed = 5.0f; // Speed of the player
    float player_jump_force = 5.0f; // Jump force of the player
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void FixedUpdate()
    {
        PlayerMovement();
    }
    private void PlayerMovement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        transform.Translate(Vector3.right * horizontalInput * player_speed * Time.fixedDeltaTime);
        transform.Translate(Vector3.forward * verticalInput * player_speed * Time.fixedDeltaTime);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GetComponent<Rigidbody>().AddForce(Vector3.up * player_jump_force, ForceMode.Impulse);
        }

    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            Debug.Log("Player collected a coin");
            Destroy(collision.gameObject);
        }
    }
}
