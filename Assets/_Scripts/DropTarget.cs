using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropTarget : MonoBehaviour
{
    public int points = 50;

    public AudioSource sfx;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("PlayerBall"))
        {
            sfx.Play();

            ScoreManager.AddScore(points);
            gameObject.SetActive(false);
        }
    }
}
