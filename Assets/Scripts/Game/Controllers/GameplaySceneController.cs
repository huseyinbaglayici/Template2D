using Project.Core.Services;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Game.Controllers
{
    /// <summary>Entry point of the Gameplay scene: build the game from here. The Menu button returns to the Menu.</summary>
    public sealed class GameplaySceneController : MonoBehaviour
    {
        [SerializeField] private Button _menuButton;

        private void Start()
        {
            _menuButton.onClick.AddListener(() => _ = Services.Get<SceneLoadingController>().GoToMenuAsync());
        }
    }
}
