using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class MainMenu : MonoBehaviour
{
    public GameObject mainPlayer;
    public GameObject rightController;
    public GameObject leftController;
    public GameObject locomotion;
    public GameObject spawnPoint;

    public GameObject image;
    public GameObject startButton;
    public GameObject controlsButton;
    public GameObject optionsButton;
    public GameObject quitButton;
    public GameObject backButton;
    public GameObject confirmQuitText;
    public GameObject confirmQuitButton;
    public GameObject declineQuitButton;
    public GameObject graphicsDropdown;
    public GameObject musicSliderButton;

    public UniversalRenderPipelineAsset performance;
    public UniversalRenderPipelineAsset quality;

    public TextMeshProUGUI title;
    public TextMeshProUGUI startButtonText;

    private string game = "Wizard Arts - The Game";
    private string options = "Options";
    private string controls = "Controls";
    private string quit = "Quit Game";

    private void OnTriggerEnter(Collider other)
    {
        rightController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = true;
        leftController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = true;
    }

    private void OnTriggerExit(Collider other)
    {
        rightController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = false;
        leftController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = false;
    }

    public void startGame()
    {
        locomotion.GetComponentInChildren<DynamicMoveProvider>().moveSpeed = 8;
        locomotion.GetComponentInChildren<DynamicMoveProvider>().useGravity = true;
        locomotion.GetComponentInChildren<ContinuousTurnProviderBase>().turnSpeed = 90;
        rightController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = false;
        leftController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = false;

        mainPlayer.transform.position = spawnPoint.transform.position;
        mainPlayer.transform.rotation = spawnPoint.transform.rotation;

        startButtonText.text = "Resume";

        MusicHandler.Instance.SwitchToMusic("main");
    }

    public void showControls()
    {
        title.text = controls;
        disableMainView();
        image.SetActive(true);
        backButton.SetActive(true);
    }

    public void showOptions()
    {
        title.text = options;
        disableMainView();
        graphicsDropdown.SetActive(true);
        musicSliderButton.SetActive(true);
        backButton.SetActive(true);
    }

    public void quitGame()
    {
        title.text = quit;
        disableMainView();
        confirmQuitText.SetActive(true);
        confirmQuitButton.SetActive(true);
        declineQuitButton.SetActive(true);
    }

    public void confirmQuit()
    {
#if UNITY_EDITOR
        // Application.Quit() does not work in the editor so
        // UnityEditor.EditorApplication.isPlaying need to be set to false to end the game
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void declineQuit()
    {
        enableMainView();
    }

    public void back()
    {
        enableMainView();
    }

    public void enableMainView()
    {
        title.text = game;

        backButton.SetActive(false);
        image.SetActive(false);
        graphicsDropdown.SetActive(false);
        musicSliderButton.SetActive(false);
        confirmQuitText.SetActive(false);
        confirmQuitButton.SetActive(false);
        declineQuitButton.SetActive(false);

        startButton.SetActive(true);
        controlsButton.SetActive(true);
        optionsButton.SetActive(true);
        quitButton.SetActive(true);
    }

    public void disableMainView()
    {
        startButton.SetActive(false);
        controlsButton.SetActive(false);
        optionsButton.SetActive(false);
        quitButton.SetActive(false);
    }

    public void setQualitySettings()
    {
        if (QualitySettings.renderPipeline == performance)
        {
            QualitySettings.renderPipeline = quality;
        }
        else
        {
            QualitySettings.renderPipeline = performance;
        }
    }

    public void setMusic()
    {
        MusicHandler.Instance.audioSource.volume = musicSliderButton.GetComponentInChildren<Slider>().value;
    }
}
