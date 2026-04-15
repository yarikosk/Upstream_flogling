using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Drawing;
using TMPro;
using UnityEngine;
using Color = UnityEngine.Color;
using Random = UnityEngine.Random;

public class FriendMessageController : MonoBehaviour
{
    [SerializeField] private GameObject _messageBubble;
    [SerializeField] private TextMeshProUGUI _messageTMP;
    [SerializeField] private Color _colorSelectText;
    private string _color => ColorUtility.ToHtmlStringRGB(_colorSelectText);

    private String _startMessage => $"Maybe these are real iceberg pieces? I'll just <color=#{_color}>grab myself</color>, <color=#{_color}>pull back</color>... and <color=#{_color}>jump</color>! Hop, hop, hop across the lilies and ice... until I see it!";
    private String _startSupportMessage = "Oh! Um... you really jumped toward the iceberg? I... I believe in you! Don't give up! I'll wait for you — just promise to tell me about the iceberg!";
    private String _endMessage = "Did you make it?! Did you see the iceberg?! Thank you! Thank you for not giving up! I really wanted you to make it. Thanks. Thanks. Thank you.";
    private static readonly List<String> _messages = new List<String>{
        "Don't give up!",
        "I believe in you!",
        "It's okay, you can do it!",
        "You will definitely succeed!",
        "It's okay, I believe in you!",
        "It's okay, I believe you can do it!",
        "Thank you for trying.",
        "Thank you for being.",
        "Thank you for going on.",
        "Thank you for moving forward.",
        "Let's! You can do it!"
    };

    [SerializeField] private GameObject _endCollider;

    private bool _end = false;
    private bool _start = true;
    private bool _startSupport = false;
    private bool _isInTrigger = false;

    public bool End
    {
        get => _end;
        set => _end = value;
    }


    private void Start()
    {
        _messageTMP = _messageBubble.GetComponentInChildren<TextMeshProUGUI>();
        _messageTMP.SetText(_startMessage);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !_isInTrigger)
        {
            _isInTrigger = true;
            _messageBubble.SetActive(true);
            if (_end)
            {
                _messageTMP.SetText(_endMessage);
            }
            else if (_start)
            {
                _messageTMP.SetText(_startMessage);
                _start = false;
                _startSupport = true;
            }
            else if (_startSupport)
            {
                _messageTMP.SetText(_startSupportMessage);
                _startSupport = false;
            }
            else {
                int rand = Random.Range(0, _messages.Count - 1);
                _messageTMP.SetText(_messages[rand]);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isInTrigger = false;
            _messageBubble.SetActive(false);
        }
    }
}
