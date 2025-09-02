#if UNITY_EDITOR
using UnityEditor.Recorder;
using UnityEditor.Recorder.Input;
using UnityEngine;

public class AutoExport : MonoBehaviour
{
    private RecorderController controller;

    void Start()
    {
        var settings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
        controller = new RecorderController(settings);

        var movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
        movie.name = "FinalExport";
        movie.enabled = true;
        movie.outputFormat = MovieRecorderSettings.OutputFormat.MP4;
        movie.videoBitRateMode = VideoBitrateMode.High;
        movie.imageInputSettings = new GameViewInputSettings
        {
            outputWidth = 1920,
            outputHeight = 1080
        };
        movie.audioInputSettings.preserveAudio = true;
        movie.outputFile = "FinalFilm";

        settings.AddRecorderSettings(movie);
        settings.SetRecordModeToManual();
        settings.FrameRate = 30.0f;

        controller.PrepareRecording();
        controller.StartRecording();
    }

    void OnApplicationQuit() { controller.StopRecording(); }
}
#endif
