using UnityEngine;

public class MoveHorizontalCommand : ICommand
{
    private readonly Transform _target;
    private readonly float _direction;
    private readonly float _speed;
    private readonly float _deltaTime;
    private readonly float _minX;
    private readonly float _maxX;

    public MoveHorizontalCommand(Transform target, float direction, float speed, float deltaTime, float minX, float maxX)
    {
        _target = target;
        _direction = direction;
        _speed = speed;
        _deltaTime = deltaTime;
        _minX = minX;
        _maxX = maxX;
    }

    public void Execute()
    {
        float newX = _target.position.x + (_direction * _speed * _deltaTime);
        newX = Mathf.Clamp(newX, _minX, _maxX);

        _target.position = new Vector3(newX, _target.position.y, _target.position.z);
    }
}