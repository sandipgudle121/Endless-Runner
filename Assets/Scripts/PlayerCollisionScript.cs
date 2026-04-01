using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PlayerCollisionScript : MonoBehaviour
{
    public PlayerScript playerScript;
    public ScoringScript score; 
    public GameControllerScript gameController;
    public AudioSource audioSource;
    public AudioSource audioSource1;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Collectables")
        {
            score.AddScore(1);
            audioSource.Play();
            Destroy(other.gameObject);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.tag == "Obstacles")
        {
            audioSource1.Play();
            gameController.GameOver();
            playerScript.enabled = false;
        }
    }
}
