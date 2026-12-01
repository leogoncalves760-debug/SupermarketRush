using UnityEngine;

public class HandGrabSensor : MonoBehaviour
{
    private CollectibleItem nearbyItem;
    
    [SerializeField] private StageManager stageManager;

    private void OnTriggerEnter(Collider other)
    {
        DetectItem(other);
    }

    private void OnTriggerStay(Collider other)
    {
        DetectItem(other);
    }

    private void OnTriggerExit(Collider other)
    {
        CollectibleItem item =
            other.GetComponentInParent<CollectibleItem>();

        if (item != null && item == nearbyItem)
        {
            nearbyItem = null;
        }
    }

    private void DetectItem(Collider other)
    {
        CollectibleItem item =
            other.GetComponentInParent<CollectibleItem>();

        if (item != null)
        {
            nearbyItem = item;
        }
    }
    public void TryGrab()
    {
        if (nearbyItem == null)
        {
            Debug.Log("No collectible close to the hand.");
            return;
        }

        if (stageManager == null)
        {
            Debug.LogError("StageManager is not assigned!");
            return;
        }

        CollectibleItem itemToGrab = nearbyItem;
        nearbyItem = null;
        
        stageManager.TryCollectItem(itemToGrab);
    }
}