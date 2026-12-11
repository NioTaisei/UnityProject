using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private InputAction _inputMove;
    public GameObject resetUI;

    public GameObject Ball;
    private bool isGameover = false;

    private void Start()
    {
        _inputMove = InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        //移動処理
        float speed = 5.0f; //1秒間に3D空間を1移動する
        var inputValue = _inputMove.ReadValue<Vector2>();
        var direction = new Vector3(inputValue.x, 0, 0).normalized * speed * Time.deltaTime;
        this.transform.Translate(direction, Space.World);

        //GameOver処理
        if ((Ball.transform.position.y < 0.7) && !isGameover)
        {
            isGameover = true;
            Instantiate(resetUI);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        var layerName = LayerMask.LayerToName(collision.gameObject.layer);
        if (layerName == "Ball")
        {
            Vector3 ballv = Vector3.Normalize(collision.gameObject.transform.position - this.gameObject.transform.position);
            collision.rigidbody.linearVelocity = ballv * 20;
        }
    }
}