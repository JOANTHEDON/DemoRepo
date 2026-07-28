using UnityEngine;

public class ProjectileScript : MonoBehaviour {
    [SerializeField] private Transform player;
    [SerializeField] private float speed;
    private Vector3 playerPosition;


    private void Awake() {
        playerPosition = player.position;
    }
    private void Update() {
        transform.position = Vector3.MoveTowards(transform.position, playerPosition, speed * Time.deltaTime);
    }
    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag("Player")) {
            Destroy(gameObject);
        }
    }
}
