using PatronsCollab.Player;
using UnityEngine;

namespace PatronsCollab.Bootstrap
{
    /// <summary>
    /// Wires camera to the player at runtime if references were not set in the editor.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] ThirdPersonMotor player;
        [SerializeField] ThirdPersonCamera followCamera;

        void Awake()
        {
            if (player == null)
                player = FindFirstObjectByType<ThirdPersonMotor>();

            if (followCamera == null)
                followCamera = FindFirstObjectByType<ThirdPersonCamera>();

            if (player != null && followCamera != null)
                followCamera.SetTarget(player.CameraPivot);
        }
    }
}
