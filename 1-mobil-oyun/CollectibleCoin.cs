using UnityEngine;

public class CollectibleCoin : MonoBehaviour
{
    public ScoreManager scoreManager;
    public int pointValue = 1;
    public AudioClip collectSound;

    public float rotateSpeed = 90f;

    private bool collected = false;

    private void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        CharacterController controller = other.GetComponent<CharacterController>();

        if (controller == null)
            controller = other.GetComponentInParent<CharacterController>();

        if (controller == null)
            return;

        collected = true;

        if (scoreManager != null)
            scoreManager.AddScore(pointValue);

        if (collectSound != null)
            AudioSource.PlayClipAtPoint(collectSound, transform.position);

        Destroy(gameObject);
    }
}