using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class InGameSongSelector : MonoBehaviour
{
    [Header("UI")]
    public TMP_Dropdown dropdown;   // SongDropdown (TMP)
    public TMP_Text songLabel;      // SongLabel (TMP)
    public GameObject menuPanel;    // MenuPanel (để ẩn/hiện)

    [Header("Game")]
    public RhythmGame rhythm;       // kéo GameManager (RhythmGame)

    private readonly List<string> songs = new();
    private string currentSong = "";

    void Awake()
    {
        if (!dropdown) dropdown = GetComponentInChildren<TMP_Dropdown>(true);
        if (!songLabel) songLabel = GameObject.Find("SongLabel")?.GetComponent<TMP_Text>();
        if (!rhythm) rhythm = UFind.First<RhythmGame>();
        if (!menuPanel) menuPanel = gameObject;

        if (dropdown != null) dropdown.onValueChanged.AddListener(OnChange);
    }

    void Start() => LoadSongsFromResources();

    void LoadSongsFromResources()
    {
        songs.Clear();
        if (dropdown) dropdown.ClearOptions();

        AudioClip[] clips = Resources.LoadAll<AudioClip>("Audio");
        foreach (var c in clips) if (c) songs.Add(c.name);

        if (dropdown) dropdown.AddOptions(songs);

        if (songs.Count > 0)
        {
            currentSong = songs[0];
            if (songLabel) songLabel.text = currentSong;
        }
        else
        {
            if (songLabel) songLabel.text = "Không thấy bài (Assets/Resources/Audio)";
        }
    }

    public void OnChange(int index)
    {
        if (index < 0 || index >= songs.Count) return;
        currentSong = songs[index];
        if (songLabel) songLabel.text = currentSong;
    }

    public void OnPlay()
    {
        if (songs.Count == 0 || string.IsNullOrEmpty(currentSong)) return;
        rhythm?.StartSong(currentSong);

        // Bật HUD để hiện điểm + nút Pause
        var gf = UFind.First<GameFlow>();
        if (gf) gf.ShowHUD();

        if (menuPanel) menuPanel.SetActive(false);
    }

    // Cho GameFlow gọi khi Retry
    public void PlayAgain()
    {
        if (string.IsNullOrEmpty(currentSong)) return;
        rhythm?.StartSong(currentSong);

        var gf = UFind.First<GameFlow>();
        if (gf) gf.ShowHUD();

        if (menuPanel) menuPanel.SetActive(false);
    }
}
