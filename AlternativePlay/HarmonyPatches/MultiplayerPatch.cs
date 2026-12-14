using HarmonyLib;
using UnityEngine;

namespace AlternativePlay.HarmonyPatches
{
    [HarmonyPatch(typeof(MultiplayerLobbyConnectionController), "HandleMultiplayerSessionManagerConnected")]
    public class MultiplayerPatch
    {
        public static MultiplayerLobbyConnectionController.LobbyConnectionType connectionType;
        private static void Postfix(MultiplayerLobbyConnectionController __instance)
        {
            connectionType = __instance.connectionType;
        }
    }

    [HarmonyPatch(typeof(MultiplayerLocalActivePlayerGameplayManager), "Start")]
    public class MultiplayerLocalActivePlayerGameplayManagerPatch
    {
        internal static SaberManager multiplayerSaberManager = null;
        private static void Postfix(MultiplayerLocalActivePlayerGameplayManager __instance, SaberManager ____saberManager)
        {
            multiplayerSaberManager = ____saberManager;
#if DEBUG
            AlternativePlay.Logger.Notice($"SaberManager Set in MultiplayerLocalActivePlayerGameplayManager");
#endif
        }

        [HarmonyPatch(typeof(MultiplayerLocalActivePlayerGameplayManager), "OnDisable")]
        private static void Prefix()
        {
            multiplayerSaberManager = null;
            MultiplayerSyncStateManagerPatch.ClearSaberPoses();
        }
    }

    [HarmonyPatch(typeof(MultiplayerSyncStateManager<NodePoseSyncState, NodePoseSyncState.NodePose, PoseSerializable, NodePoseSyncStateNetSerializable, NodePoseSyncStateDeltaNetSerializable>), "LateUpdate")]
    public class MultiplayerSyncStateManagerPatch
    {
        private static PoseSerializable _leftSaber = new PoseSerializable();
        private static PoseSerializable _rightSaber = new PoseSerializable();
        private static bool _hasLeftSaber;
        private static bool _hasRightSaber;

        private static void Prefix(LocalMultiplayerSyncState<NodePoseSyncState, NodePoseSyncState.NodePose, PoseSerializable> ____localState)
        {
            // Only send our saber poses while we are in a multiplayer level and moving the sabers ourselves.
            // Otherwise (lobby, or a mode that leaves the sabers alone) the game's own controller poses are sent.
            if (____localState == null || MultiplayerLocalActivePlayerGameplayManagerPatch.multiplayerSaberManager == null) { return; }

            if (_hasLeftSaber) { ____localState[NodePoseSyncState.NodePose.LeftController] = _leftSaber; }
            if (_hasRightSaber) { ____localState[NodePoseSyncState.NodePose.RightController] = _rightSaber; }
        }

        internal static void SetMultiplayerLeftSaberPose(Pose leftSaberPose)
        {
            _leftSaber.position = leftSaberPose.position;
            _leftSaber.rotation = leftSaberPose.rotation;
            _hasLeftSaber = true;
        }

        internal static void SetMultiplayerRightSaberPose(Pose rightSaberPose)
        {
            _rightSaber.position = rightSaberPose.position;
            _rightSaber.rotation = rightSaberPose.rotation;
            _hasRightSaber = true;
        }

        /// <summary>
        /// Forgets the saved saber poses so they are not sent after the multiplayer level ends
        /// </summary>
        internal static void ClearSaberPoses()
        {
            _leftSaber = new PoseSerializable();
            _rightSaber = new PoseSerializable();
            _hasLeftSaber = false;
            _hasRightSaber = false;
        }
    }

}
