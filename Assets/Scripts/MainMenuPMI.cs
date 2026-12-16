using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuPMI : MonoBehaviour
{
    [Header("Game Cards")]
    [SerializeField] private GameObject[] gameCards;

    [Header("Nama Scene Game Anggota")]
    [SerializeField] private string ditoScene;
    [SerializeField] private string ilhamScene;
    [SerializeField] private string gilangScene;
    [SerializeField] private string farhanScene;

    [Header("Loading Scene")]
    [SerializeField] private string loadingScene = "LoadingScene";

    private int currentCardIndex = 0;

    private void Start()
    {
        ShowCard(currentCardIndex);
    }

    // Menampilkan card berdasarkan index
    private void ShowCard(int index)
    {
        for (int i = 0; i < gameCards.Length; i++)
        {
            gameCards[i].SetActive(i == index);
        }
    }

    // Tombol NEXT
    public void NextCard()
    {
        if (currentCardIndex >= gameCards.Length - 1)
            return;

        currentCardIndex++;
        ShowCard(currentCardIndex);
    }

    // Tombol BACK
    public void BackCard()
    {
        if (currentCardIndex <= 0)
            return;

        currentCardIndex--;
        ShowCard(currentCardIndex);
    }

    // Game milik Dito
    public void Dito()
    {
        LoadGame(ditoScene);
    }

    // Game milik Ilham
    public void Ilham()
    {
        LoadGame(ilhamScene);
    }

    // Game milik Gilang
    public void Gilang()
    {
        LoadGame(gilangScene);
    }

    // Game milik Farhan
    public void Farhan()
    {
        LoadGame(farhanScene);
    }

    // Memuat game melalui Loading Screen
    private void LoadGame(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("Nama scene belum diisi!");
            return;
        }

        LoadingScreen.TargetScene = sceneName;
        SceneManager.LoadScene(loadingScene);
    }

    // Keluar dari game
    public void ExitGame()
    {
        Application.Quit();
    }
}