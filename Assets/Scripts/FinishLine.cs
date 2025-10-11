using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [SerializeField] float sceneLoadDelay = 1;
    [SerializeField] ParticleSystem collisionParticles;
    bool alreadyHit = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //If the player's collision hitboxes are what collided,
        //Skip
        if (alreadyHit)
            return;
        int layerIndex = LayerMask.NameToLayer("Player");
        if (collision.gameObject.layer == layerIndex)
        {
            ScoreManager.instance.AddScore(500);
            collisionParticles.Play();
            Invoke("ReloadScene", sceneLoadDelay);
            alreadyHit = true;
        }
    }
    void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
