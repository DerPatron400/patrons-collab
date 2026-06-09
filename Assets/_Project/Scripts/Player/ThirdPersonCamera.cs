using UnityEngine;

namespace PatronsCollab.Player
{
    /// <summary>
    /// Simple follow camera that tracks the player's camera pivot.
    /// </summary>
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Vector3 offset = new(0f, 0f, -4f);
        [SerializeField] float followSmoothing = 12f;

        void LateUpdate()
        {
            if (target == null)
                return;

            var desiredPosition = target.TransformPoint(offset);
            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                followSmoothing * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                target.rotation,
                followSmoothing * Time.deltaTime);
        }

        public void SetTarget(Transform newTarget) => target = newTarget;
    }
}
