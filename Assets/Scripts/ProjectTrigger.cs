using System.Collections.Generic;
using UnityEngine;

public class ProjectTrigger : MonoBehaviour {
    [SerializeField] private List<GameObject> listGameObject;

    private void OnTriggerEnter(Collider other) {
        foreach (var item in listGameObject) {
            item.gameObject.SetActive(true);
        }
    }

}
