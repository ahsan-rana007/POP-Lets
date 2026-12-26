using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Vector2 swipePosLastFrame;
    private Vector2 swipePosCurrentFrame;
    private Vector2 currentSwipe;
    public bool thiscanmove, done, startmove, movement;
    private int minSwipeRecognition = 500;
    public Vector3 direction, livedirection;
    public Vector3 gohere, thisside;
    RaycastHit live;
    public float dis;
    public int numberofpops;
    void Start()
    {
        numberofpops = GameObject.Find("POP Holder").transform.childCount;
        thiscanmove = done = true;
    }
    void Update()
    {
        if (done)
        {
            if (thiscanmove)
            {
                if (Input.GetMouseButton(0))
                {
                    swipePosCurrentFrame = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
                    if (swipePosLastFrame != Vector2.zero)
                    {
                        currentSwipe = swipePosCurrentFrame - swipePosLastFrame;

                        if (currentSwipe.sqrMagnitude < minSwipeRecognition)
                        {
                            return;
                        }
                        currentSwipe.Normalize();
                        if (currentSwipe.x > -0.5f && currentSwipe.x < 0.5f)
                        {
                            if (currentSwipe.y > 0)
                            {
                                forwardmove();

                            }
                            else
                            {
                                backmove();
                            }
                        }
                        if (currentSwipe.y > -0.5f && currentSwipe.y < 0.5f)
                        {
                            if (currentSwipe.x > 0)
                            {
                                rightmove();

                            }
                            else
                            {
                                leftmove();
                            }

                        }
                    }
                    swipePosLastFrame = swipePosCurrentFrame;
                }
            }
        }
        if (movement)
        {
            transform.position = Vector3.MoveTowards(transform.position, gohere, 2.5f * Time.smoothDeltaTime);
            if (transform.position == gohere)
            {
                checkformovement();
            }
        }

    }
    public void forwardmove()
    {
        direction = livedirection = Vector3.forward;
        thisside = new Vector3(0, 0, 0.25f);
        checkformovement();
    }
    public void backmove()
    {
        direction = livedirection = Vector3.back;
        thisside = new Vector3(0, 0, -0.25f);
        checkformovement();
    }
    public void leftmove()
    {
        direction = livedirection = Vector3.left;
        thisside = new Vector3(-0.25f, 0, 0);
        checkformovement();
    }
    public void rightmove()
    {
        direction = livedirection = Vector3.right;
        thisside = new Vector3(0.25f, 0, 0);
        checkformovement();
    }
    public void checkformovement()
    {
        Physics.Raycast(transform.position, livedirection, out live, 0.25f);
        if (live.collider == null)
        {
            enables();
        }
        else
        {
            movement = false;
            thiscanmove = true;
        }
    }
    public void enables()
    {
        gohere = transform.position + thisside;
        startmove = true;
        movement = true;
        thiscanmove = false;
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "POP")
        {
            other.gameObject.GetComponent<Collider>().enabled = false;
            numberofpops--;
            if (AudioManager.instance)
            {
                AudioManager.instance.Play("pop");
            }
            other.gameObject.GetComponent<MeshRenderer>().material = GetComponent<MeshRenderer>().material;
            other.gameObject.transform.parent.GetComponent<MeshRenderer>().material = GetComponent<MeshRenderer>().material;
            other.gameObject.transform.parent.parent.GetComponent<GroundPlan>().pop.transform.GetChild(0).GetComponent<SkinnedMeshRenderer>().material =
                GetComponent<MeshRenderer>().material;
            other.gameObject.transform.parent.parent.GetComponent<GroundPlan>().popit = true;
            if (numberofpops == 0)
            {
                StartCoroutine(UiManager.Instance.levelclear2());
                done = false;
            }
        }
    }
}
