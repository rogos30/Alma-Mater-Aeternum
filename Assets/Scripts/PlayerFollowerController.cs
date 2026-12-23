using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerFollowerController : Interactable
{
    [SerializeField] private Transform target;
    [Range(0.5f, 10f)][SerializeField] public float moveSpeed;
    public float distanceFromTarget;
    public float delay = 0.5f;
    List<Vector3> waypoints = new List<Vector3>();

    Animator animator;
    bool isFacingRight = false, enableDeletingWaypoints = false;
    float timeWithNoMovement, timeToNextWaypoint;
    [SerializeField] float waypointDelay = 0.2f;
    Vector3 lastTargetPosition;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        transform.position = target.position;
        timeWithNoMovement = 0f;
        waypoints.Add(target.position);
        timeToNextWaypoint = waypointDelay;
        lastTargetPosition = target.position;
    }

    // Update is called once per frame
    void Update()
    {
        bool targetIsMoving = lastTargetPosition != target.position;
        if (!enableDeletingWaypoints) enableDeletingWaypoints = Vector2.Distance(transform.position, target.position) > distanceFromTarget;
        timeToNextWaypoint -= Time.deltaTime;
        if (timeToNextWaypoint <= 0 && targetIsMoving)
        {
            waypoints.Add(target.position);
            timeToNextWaypoint = waypointDelay;
        }
        if (waypoints.Count > 0)
        {
            Vector2 difference = waypoints[0] - transform.position;
            if (targetIsMoving)
            {
                HandleMovement(difference);
            }
            
            float totalDistance = 0f;
            for (int i = 0; i < waypoints.Count - 1; i++)
            {
                totalDistance += Vector2.Distance(waypoints[i], waypoints[i + 1]);
            }
            if (Vector2.Distance(transform.position, target.position) > distanceFromTarget * 4)
            { // too far from the target, teleport to it
                transform.position = target.position;
                waypoints.Clear();
                enableDeletingWaypoints = false;
            }
            else if (totalDistance > distanceFromTarget)
            {
                Vector3 newPos = Vector2.MoveTowards(transform.position, waypoints[0], moveSpeed * Time.deltaTime);
                newPos.z = newPos.y;
                transform.position = newPos;
            }
            if (waypoints.Count > 0 && Vector2.Distance(transform.position, waypoints[0]) < 0.1f && targetIsMoving && enableDeletingWaypoints)
            {
                waypoints.RemoveAt(0);
            }
        }

        if (!targetIsMoving)
        {
            timeWithNoMovement += Time.deltaTime;
            if (timeWithNoMovement >= 0.15f)
            {
                animator.SetInteger("isWalking", 0);
            }
        }
        lastTargetPosition = target.position;
    }

    void HandleMovement(Vector2 difference)
    {
        double angle = Math.Abs(Math.Atan(difference.x / difference.y) * 180 / Math.PI);
        if (angle > 46)
        {
            MoveHorizontal(difference.x >= 0);
        }
        else
        {
            MoveVertical(difference.y >= 0);
        }
        timeWithNoMovement = 0f;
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
        if (up)
        {
            animator.SetInteger("isWalking", 1);
        }
        else
        {
            animator.SetInteger("isWalking", 2);
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }

    public override void Interact()
    {
        return;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("VisionCone"))
        {
            //Debug.Log("AAAAAAAAA");
            other.GetComponentInParent<PatrolNPCController>().CheckIfPlayerInSight();
        }
        else if (other.CompareTag("PursuitKillZone"))
        {
            var component = other.GetComponentInParent<PatrolNPCController>();
            if (component != null)
            {
                component.killZoneEngaged = true;
                return;
            }
            other.GetComponentInParent<StationaryBlockNPCController>().killZoneEngaged = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("VisionCone"))
        {
            //Debug.Log("BBBBBBBBB");
            other.GetComponentInParent<PatrolNPCController>().PlayableLeaveSight();
        }
    }
}
