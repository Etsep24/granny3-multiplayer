using UnityEngine;

public class TriggerNearbyBasket : MonoBehaviour
{
    public GameObject player;
    public BoxCollider collisionBasketCollider;
    public Renderer rendererBasketCollider;
    public GameObject placeBasketCollision;

    private void Awake()
    {
        if (placeBasketCollision == null && collisionBasketCollider != null)
            placeBasketCollision = collisionBasketCollider.gameObject;
        if (placeBasketCollision == null)
        {
            var balloon = Object.FindFirstObjectByType<BalloonLogic>();
            if (balloon != null)
            {
                foreach (var t in balloon.GetComponentsInChildren<Transform>(true))
                {
                    if (t.name == "PlaceBasketCollision") { placeBasketCollision = t.gameObject; break; }
                }
            }
        }
        if (placeBasketCollision == null)
        {
            foreach (var rp in Object.FindObjectsByType<RegPuzzle>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (rp.name == "PlaceBasketCollision") { placeBasketCollision = rp.gameObject; break; }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (placeBasketCollision != null) placeBasketCollision.SetActive(true);
        if (rendererBasketCollider != null) rendererBasketCollider.enabled = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (rendererBasketCollider != null) rendererBasketCollider.enabled = false;
    }
}
