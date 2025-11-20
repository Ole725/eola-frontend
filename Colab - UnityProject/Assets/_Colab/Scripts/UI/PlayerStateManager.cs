using UnityEngine;

namespace _Colab.Scripts.UI
{
   public enum GameState
   {
      LoggedOut,
      Offline,
      Normal,
      Chatting,
      PlacingPrefab,
      Menu,
      BuildMode,
      EmoteWheel,
      ScreenShotMode,
      Instructions,
      Sitzplaner,
   }

   public class GameStateManager : MonoBehaviour
   {
      public static GameStateManager Instance;

      public GameState CurrentState = GameState.LoggedOut;

      private void Awake()
      {
         if (Instance == null)
         {
            Instance = this;
         }
         else
         {
            Destroy(gameObject);
         }

         EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.GameStateChanged, OnGameStateChanged);
         EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, OnLocalPlayerObjectSpawned);
      }

      private void OnLocalPlayerObjectSpawned(object obj)
      {
         CurrentState = GameState.Normal;
      }

      private void OnGameStateChanged(object obj)
      {
         CurrentState = obj is GameState state ? state : GameState.Normal;
      }
   }
}