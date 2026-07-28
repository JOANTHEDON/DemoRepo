using UnityEngine;

public class Dropper : MonoBehaviour {

    private Rigidbody rb;
    private void Awake() {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }
    // Update is called once per frame
    void Update() {
        if (Time.time >= 5) {
            rb.useGravity = true;
        }
    }
}
