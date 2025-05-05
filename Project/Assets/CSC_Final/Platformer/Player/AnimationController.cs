using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationController : MonoBehaviour
{
    Player_Controller player;
    Animator animator;
    // Update is called once per frame
    string animationState = "";

    void Start() {
        player = GetComponentInParent<Player_Controller>();
        animator = GetComponent<Animator>();
    }

    void Update() {
        if(player.currentlyDashing) {
            animationState = "Dashing";
        }
        else if(player.frameInput.Move.x != 0) {
            animationState = "Walking";
        }
        else {
            animationState = "Idle";
        }
        animator.SetTrigger(animationState);
    }
}
