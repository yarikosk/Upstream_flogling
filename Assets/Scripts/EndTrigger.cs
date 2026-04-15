using Unity.VisualScripting;
using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    [SerializeField] private FriendMessageController _friend;
    [SerializeField] private CameraMovement _camera;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _friend.End = true;
            _camera.LookAtIcebearg();
        }
    }
}
