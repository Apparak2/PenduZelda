using JetBrains.Annotations;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using Unity.VisualScripting;

public class GameControllerScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI proposedLettersBlock;
    [SerializeField] private TextMeshProUGUI hiddenWord;
    [SerializeField] private TextMeshProUGUI attemptsLeft;
    [SerializeField] private Button submitButton;
    [SerializeField] private TMP_InputField letterInput;

    [SerializeField] private string attemptsMessage = "Tentatives restantes : ";

    [SerializeField] private GameObject hangman;
    private int _nbGuesses;
    private const int MaxGuesses = 6;

    private char[] _guessingWord;
    private const string WordToFind = "HYRULE";
    private const char HidingChar = '_';

    private string _proposedLettersList;
    private void InitializeGame()
    {
        _nbGuesses = MaxGuesses;
        attemptsLeft.text = attemptsMessage + _nbGuesses.ToString();

        _guessingWord = new string(HidingChar, WordToFind.Length).ToCharArray();
        hiddenWord.text = new string(_guessingWord);

        _proposedLettersList = "";
        proposedLettersBlock.text = _proposedLettersList;

        EmptyLetterInput();
    }
    private void EmptyLetterInput()
    {
        letterInput.text = "";
        letterInput.interactable = true;
        letterInput.ActivateInputField();
    }
    public void CheckLetterFromInput()
    {
        string proposedLetter = letterInput.text;
        if (ValidateInput(proposedLetter))
        {
            char proposedChar = proposedLetter.ToUpper()[0];
            if (WordToFind.Contains(proposedChar))
            {
                int posLetter = Array.IndexOf(_guessingWord, proposedChar);
                _guessingWord[posLetter] = proposedChar;
                hiddenWord.text = new string(_guessingWord);

            }
            else
            {
                Debug.Log("La lettre n'est pas dans le mot");
            }
        }
        else
        {
            Debug.Log("Ce n'est pas valide !");
        }

        
    }
    private bool ValidateInput(string proposedLetter)
    {
        return ((proposedLetter.Length == 1) && (Char.IsLetter(proposedLetter, 0))) ? true : false ;
    }
    private void CheckGameOver()
    {

    }

    private void Start()
    {
        InitializeGame();
    }
}
