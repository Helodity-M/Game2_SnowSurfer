using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{
    [SerializeField] float sceneLoadDelay = 1;
    [SerializeField] ParticleSystem crashParticles;
    PlayerMovement controller;


    private void Start()
    {
        controller = GetComponent<PlayerMovement>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");
        if (collision.gameObject.layer == layerIndex)
        {
            crashParticles.Play();
            controller.canControlPlayer = false;
            Invoke("ReloadScene", sceneLoadDelay);
        }
    }
    void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}
