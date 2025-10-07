using System.Collections;
using UnityEngine;

public class FallAnimation : MonoBehaviour
{
    private Vector3 placement;
    public float timeLongWillFall = 0.2f;

    private void Start()
    {
        //get the position
        placement = transform.position;
        //set it in the sky
        gameObject.transform.position += Vector3.up * 10;
        StartCoroutine(Drop());
    }

    private IEnumerator Drop()
    {
        //the position where the tile is currently
        Vector3 position = gameObject.transform.position;
        float currTime = 0f;

        do
        {
            gameObject.transform.position = Vector3.Lerp(position, placement, currTime / timeLongWillFall);
            currTime += Time.deltaTime;
            yield return null;
        } while (currTime < timeLongWillFall);

        gameObject.transform.position = placement;
    }
}
