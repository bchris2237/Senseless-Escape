using System.Collections.Generic;
using UnityEngine;

public class TouchObjectives : MonoBehaviour
{
    [Tooltip("Objects the player must touch. Each one needs a Box Collider.")]
    public List<GameObject> objects = new List<GameObject>();

    [Tooltip("Extra reach, so brushing the surface always counts")]
    public float touchPadding = 0.15f;

    [Tooltip("Untick to hide the objects. They can still be touched.")]
    public bool showObjects = true;

    private readonly HashSet<int> touched = new HashSet<int>();    // touched at least once
    private readonly HashSet<int> touchingNow = new HashSet<int>(); // touching this frame
    private bool hasWon = false;

    void Start()
    {
        // Make the box colliders triggers so the player can walk inside
        foreach (GameObject target in objects)
        {
            if (target == null) continue;

            BoxCollider box = target.GetComponent<BoxCollider>();
            if (box != null) box.isTrigger = true;
            else Debug.LogWarning(target.name + " needs a Box Collider");
        }

        ApplyVisibility();
    }

    // Call this from a button or another script to show or hide the objects
    public void ToggleVisibility()
    {
        showObjects = !showObjects;
        ApplyVisibility();
    }

    void ApplyVisibility()
    {
        foreach (GameObject target in objects)
        {
            if (target == null) continue;

            foreach (Renderer r in target.GetComponentsInChildren<Renderer>())
            {
                r.enabled = showObjects;
            }
        }
    }

    void Update()
    {
        ApplyVisibility(); // lets you tick the box while the game is running

        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        for (int i = 0; i < objects.Count; i++)
        {
            if (IsTouched(objects[i], players))
            {
                // Add returns true only on the first frame of contact
                if (touchingNow.Add(i))
                {
                    OnObjectTouched(i);
                }
            }
            else
            {
                touchingNow.Remove(i);
            }
        }
    }

    bool IsTouched(GameObject target, GameObject[] players)
    {
        if (target == null || !target.activeInHierarchy) return false;

        Bounds area;
        if (!TryGetObjectArea(target, out area)) return false;
        area.Expand(touchPadding * 2f);

        foreach (GameObject player in players)
        {
            // Check every solid collider on the player, including child objects
            foreach (Collider c in player.GetComponentsInChildren<Collider>())
            {
                if (c.enabled && !c.isTrigger && area.Intersects(c.bounds))
                {
                    return true;
                }
            }
        }
        return false;
    }

    // The Box Collider and the visible mesh combined, whichever reaches farther
    bool TryGetObjectArea(GameObject target, out Bounds area)
    {
        area = new Bounds();
        BoxCollider box = target.GetComponent<BoxCollider>();
        if (box == null || !box.enabled) return false;

        area = box.bounds;
        foreach (Renderer r in target.GetComponentsInChildren<Renderer>())
        {
            area.Encapsulate(r.bounds);
        }
        return true;
    }

    // Scene view only: yellow = object touch areas, green = player colliders
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        foreach (GameObject target in objects)
        {
            Bounds area;
            if (target != null && TryGetObjectArea(target, out area))
            {
                Gizmos.DrawWireCube(area.center, area.size + Vector3.one * touchPadding * 2f);
            }
        }

        Gizmos.color = Color.green;
        foreach (GameObject player in GameObject.FindGameObjectsWithTag("Player"))
        {
            foreach (Collider c in player.GetComponentsInChildren<Collider>())
            {
                if (c.enabled && !c.isTrigger)
                {
                    Gizmos.DrawWireCube(c.bounds.center, c.bounds.size);
                }
            }
        }
    }

    void OnObjectTouched(int index)
    {
        Debug.Log("you touched object " + (index + 1));
        touched.Add(index);

        if (!hasWon && touched.Count == objects.Count)
        {
            hasWon = true;
            Debug.Log("you win");
        }

        ChangeScene(index);
    }

    void ChangeScene(int index)
    {
        // TODO: put your scene change here.
        // "index" is the object's position in the list, starting at 0.
    }
}