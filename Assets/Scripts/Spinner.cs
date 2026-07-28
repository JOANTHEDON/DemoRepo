using UnityEngine;

public class Spinner : MonoBehaviour {
    [SerializeField] private float speed = 3f;
    [SerializeField] private float yRotate = 3f;
    private void Update() {
        transform.Rotate(0, yRotate * speed * Time.deltaTime, 0);
    }
}
