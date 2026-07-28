using TMPro;
using UnityEngine;

public class PlayerHit : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI scoreText;
    private int hitCount = 0;
    private Rigidbody rb;
    private Move moveScript;

    private void Start() {
        rb = GetComponent<Rigidbody>();
        moveScript = GetComponent<Move>();
    }
    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag("Obstacles") && collision.gameObject.GetComponent<MeshRenderer>().material.color != Color.red) {
            ChangeColor(collision.gameObject, Color.red);
            rb.constraints = RigidbodyConstraints.None;
            rb.useGravity = true;
            moveScript.enabled = false;
        }


    }
    private void OnCollisionExit(Collision collision) {

    }
    private void OnCollisionStay(Collision collision) {
        Debug.Log("Stay Stay");
    }

    private void ChangeColor(GameObject gameObject, Color color) {
        hitCount++;
        gameObject.GetComponent<MeshRenderer>().material.color = color;
        scoreText.text = hitCount.ToString();

    }
}
