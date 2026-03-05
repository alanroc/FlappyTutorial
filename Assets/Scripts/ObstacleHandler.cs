using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class ObstacleHandler : MonoBehaviour
{
    [SerializeField]
    private float _moveSpeed = 5f;
    [SerializeField]
    private float _minX = -20f;




    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * _moveSpeed * Time.deltaTime;

        if (transform.position.x < _minX)
        {
            Destroy(gameObject);
        }
    }
}
