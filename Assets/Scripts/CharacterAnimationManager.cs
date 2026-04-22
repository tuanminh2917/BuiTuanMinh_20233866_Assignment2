using UnityEngine;

public class CharacterAnimationManager : MonoBehaviour
{
    // play anim t??ng ?ng v?i tr?ng thái c?a player

    [SerializeField] Animator _animator;


    public void UpdateMovingParameter(float x, float y)
    {
        _animator.SetFloat("InputX", x);
        _animator.SetFloat("InputY", y);
    }
}