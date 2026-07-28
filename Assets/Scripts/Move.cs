using UnityEngine;
public class Move : MonoBehaviour {
    [SerializeField] float playerSpeed = 0.5f;
    private void Update() {
        MoveFunction();
    }
    private void MoveFunction() {
        float xValue = Input.GetAxis("Horizontal") * playerSpeed * Time.deltaTime;
        float zValue = Input.GetAxis("Vertical") * playerSpeed * Time.deltaTime;

        transform.Translate(xValue, 0, zValue);
    }
}