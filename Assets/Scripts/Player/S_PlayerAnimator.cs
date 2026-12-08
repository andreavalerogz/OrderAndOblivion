using System.Linq;
using UnityEngine;

public class S_PlayerAnimator : MonoBehaviour
{
    Animator anim;
    [SerializeField] private Transform handPosition;
    public Vector3 offset = new Vector3();
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
    private void OnAnimatorIK(int layerIndex)
    {
        anim.SetIKPosition(AvatarIKGoal.RightHand, handPosition.position + offset);
        anim.SetIKRotation(AvatarIKGoal.RightHand, handPosition.rotation);
        anim.SetIKPositionWeight(AvatarIKGoal.RightHand, 1);
        anim.SetIKRotationWeight(AvatarIKGoal.RightHand, 1);
    }
}
