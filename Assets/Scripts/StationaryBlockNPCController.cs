using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class StationaryBlockNPCController : Interactable
{
    [SerializeField] private GameObject killZone;
    [SerializeField] GameObject player;
    [SerializeField] int direction;
    [SerializeField] bool hasKillZone;
    [SerializeField] bool killZoneLosesInstantly;
    public int sideQuestId = -1;
    bool isPlayerCaught = false;
    public bool killZoneEngaged = false;
    [SerializeField] string[] onFailLine;
    [SerializeField] AudioClip[] onFailVoiceLine;
    [SerializeField] int[] onFailLineIndex;

    Animator animator;
    bool isFacingRight = false;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        if (hasKillZone)
        {
            killZone.SetActive(true);
        }
        if (direction == 0)
        {
            animator.Play("IdleDown");
        }
        else if (direction == 1)
        {
            animator.Play("IdleUp");
        }
        else if (direction == 2)
        {
            animator.Play("IdleRight");
        }
        else if (direction == 3)
        {
            animator.Play("IdleLeft");
        }
    }

    // Update is called once per frame
    new void Update()
    {
        if (killZoneEngaged && !isPlayerCaught)
        {
            Move();
        }
    }

    void Move()
    {
        if (!isPlayerCaught)
        {
            Debug.Log("killZoneEngaged");
            if (killZoneLosesInstantly)
            {
                GameOver();
            }
            else
            {
                float speed = 10;
                Vector3 newPos = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
                newPos.z = newPos.y;
                transform.position = newPos;
            }
        }
        Vector2 difference = player.transform.position - transform.position;
        double angle = Math.Abs(Math.Atan(difference.x / difference.y) * 180 / Math.PI);
        if (angle > 45)
        {
            MoveHorizontal(difference.x >= 0);
        }
        else
        {
            MoveVertical(difference.y >= 0);
        }
    }

    void MoveHorizontal(bool right)
    {
        if (right)
        {
            if (!isFacingRight)
            {
                Flip();
            }
        }
        else
        {
            if (isFacingRight)
            {
                Flip();
            }
        }
        animator.SetInteger("isWalking", 3);
    }
    void MoveVertical(bool up)
    {
        var rotation = killZone.transform.rotation;
        if (up)
        {
            rotation.z = 180;
            animator.SetInteger("isWalking", 1);
        }
        else
        {
            rotation.z = 0;
            animator.SetInteger("isWalking", 2);
        }
        killZone.transform.rotation = rotation;
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }

    public void GameOver()
    {
        isPlayerCaught = true;
        DialogueManager.instance.StartDialogue(onFailLine, onFailLineIndex, onFailVoiceLine);
        DialogueManager.instance.onDialogueEnd.AddListener(() => {
            SceneManager.LoadScene("gameOver");
        });
    }

    public override void Interact()
    {
        return;
    }
}
