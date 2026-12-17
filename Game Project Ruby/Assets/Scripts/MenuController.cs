using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace UI
{
    public class MenuController : MonoBehaviour
    {
        [SerializeField] private VisualTreeAsset settingsUxml;
        [SerializeField] private AudioSource backgroundMusic;
        public Bedrijfsinformatie bedrijfsinformatie;

        private VisualElement mainMenu;
        private VisualElement settingsMenu;
        private Slider audioSlider;

        private void Awake()
        {
            var uiDocument = GetComponent<UIDocument>();

            var root = uiDocument.rootVisualElement;
            mainMenu = root.Q<VisualElement>("MainMenuVE");
            settingsMenu = settingsUxml.CloneTree();
            settingsMenu.style.position = Position.Absolute;
            settingsMenu.style.left = 0;
            settingsMenu.style.right = 0;
            settingsMenu.style.top = 0;
            settingsMenu.style.bottom = 0;

            var startButton = mainMenu != null ? mainMenu.Q<Button>("StartButton") : null;
            var settingsButton = mainMenu != null ? mainMenu.Q<Button>("SettingsButton") : null;
            var exitButton = mainMenu != null ? mainMenu.Q<Button>("ExitButton") : null;
            var backButton = settingsMenu.Q<Button>("BackButton");

            settingsMenu.style.display = DisplayStyle.None;
            root.Add(settingsMenu);

            startButton.clicked += OpenMainGameScene;
            settingsButton.clicked += OpenSettingsMenu;
            exitButton.clicked += Application.Quit;
            backButton.clicked += BackToMainMenu;

            audioSlider = settingsMenu.Q<Slider>("AudioSlider");

            if (audioSlider == null)
            {
                Debug.LogError("AudioSlider was not found in Settings.uxml.", this);
            }
            else if (backgroundMusic == null)
            {
                Debug.LogError("Assign the BackgroundMusic AudioSource to MenuController.", this);
            }
            else
            {
                var savedVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("musicVolume", backgroundMusic.volume));

                audioSlider.lowValue = 0f;
                audioSlider.highValue = 1f;
                audioSlider.value = savedVolume;
                backgroundMusic.volume = savedVolume;
 
                audioSlider.RegisterValueChangedCallback(evt =>
                {
                    backgroundMusic.volume = evt.newValue;
                    PlayerPrefs.SetFloat("musicVolume", evt.newValue);
                });
            }

            bedrijfsinformatie.bedrijfsNaam = "Bedrijf B.V.";
        }

        private void OpenMainGameScene()
        {
            SceneManager.LoadScene("MainGame");
        }

        private void OpenSettingsMenu()
        {
            mainMenu.style.display = DisplayStyle.None;
            settingsMenu.style.display = DisplayStyle.Flex;
        }

        private void BackToMainMenu()
        {
            settingsMenu.style.display = DisplayStyle.None;
            mainMenu.style.display = DisplayStyle.Flex;
        }
    }
}
