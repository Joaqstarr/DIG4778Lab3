using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 _inputVector;
    [SerializeField]private float _speed = 5f;
    private void Update() => transform.Translate(new Vector3(_inputVector.x, 0, _inputVector.y) * Time.deltaTime * _speed, Space.World);
    
    void OnMove(InputValue value) => _inputVector = value.Get<Vector2>();
}
