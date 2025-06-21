using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EnemyMovement : ICharacterComponent
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
}
