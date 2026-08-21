using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Whisper;
using Whisper.Utils;
using UnityEngine.UI;
using TMPro;

public class StreamingMic : MonoBehaviour
{
    [SerializeField] private WhisperManager whisper;
    [SerializeField] private MicrophoneRecord microphoneRecord;

    private WhisperStream _stream;
    private PlayerController player;
    private string lastCommand = "";

    private async void Start()
    {
        _stream = await whisper.CreateStream(microphoneRecord);
        _stream.OnSegmentUpdated += OnSegmentUpdated;

        SceneManager.sceneLoaded += OnSceneLoaded;

        StartRecording();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        player = FindObjectOfType<PlayerController>();
    }

    private void StartRecording()
    {
        if (!microphoneRecord.IsRecording)
        {
            _stream.StartStream();
            microphoneRecord.StartRecord();
        }
        else
            microphoneRecord.StopRecord();
    }

    private void OnSegmentUpdated(WhisperResult segment)
    {
        string command = segment.Result.Trim().ToLower();
        //Debug.Log($"Segment updated: {command}");

        if (command == lastCommand) return;

        if (player == null) return;

        if (command.Contains("stop"))
        {
            player.StopMove();
        }
        else if (command.Contains("jump"))
        {
            player.Jump();
        }
        else if (command.Contains("go"))
        {
            player.StartMove();
        }
        else if (command.Contains("back"))
        {
            player.BackMove();
        }

        lastCommand = command;
    }
}
