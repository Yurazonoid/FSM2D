using UnityEngine;

public class FSM2D : MonoBehaviour
{
    public enum State
    {
        Idle,
        Chase,
        Attack
    }

    public State currentState;
    public Transform player;

    public float chaseDistance = 5f;
    public float attackDistance = 1.5f;
    public float speed = 3f;

    void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        switch (currentState)
        {
            case State.Idle:
                if (distance < chaseDistance)
                {
                    currentState = State.Chase;
                }
                break;

            case State.Chase:
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    player.position,
                    speed * Time.deltaTime
                );

                if (distance < attackDistance)
                {
                    currentState = State.Attack;
                }
                break;

            case State.Attack:
                Debug.Log("Enemy Attack");

                if (distance > attackDistance)
                {
                    currentState = State.Chase;
                }
                break;
        }
    }
}