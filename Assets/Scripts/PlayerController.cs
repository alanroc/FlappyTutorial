using NUnit.Framework.Constraints;
using System.Runtime.CompilerServices;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering.Universal;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float _jumpForce = 1f;
    [SerializeField]
    private GameObject _menu;

    private Rigidbody2D _rigidbody;
    private int _score = 0;
    private float _rotationMultiplier = 3f;
    public AudioSource fly;
    public AudioSource splat;


    public int Score
    {
        get { return _score; }
        
    }

    public bool IsAlive
    {
         get
        {
            return gameObject.activeSelf;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        gameObject.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || (Input.GetMouseButtonDown(0)))

        {
            _rigidbody.linearVelocityY = 10f;
            fly.Play();
        }
        transform.rotation = Quaternion.Euler(0f, 0f, _rigidbody.linearVelocityY * _rotationMultiplier);

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        splat.Play();
        gameObject.SetActive(false);
        _menu.SetActive(true);
        _score = 0;
    }

    private void OnTriggerEnter2D(Collider2D collision) 
    {
        _score += 1;
    }


}
