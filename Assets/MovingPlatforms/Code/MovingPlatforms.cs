using JetBrains.Annotations;
using System.Runtime.CompilerServices;
using UnityEditor.U2D;
using UnityEngine;

public class MovingPlatforms : MonoBehaviour
{
    [SerializeField] float speed = 0f;
    [SerializeField] GameObject platform;

    public void Update()
    {
        platform.transform.Translate(transform.forward * Time.deltaTime * speed);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Point"))
        {
            speed = -speed;
        }
    }
}
