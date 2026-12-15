using System.Collections.Generic;
using UnityEngine;
using Granny3OSP.UI;

public class CashRegisterPuzzle : MonoBehaviour
{
    public bool registerUnlocked;
    public BoxCollider[] buttonsCollision;
    public int[] buttonValues;
    public List<int> correctOrder = new List<int> { 1, 2, 3, 4 };
    public int currentIndex;
    public WorldUIToolkitDisplay codeDisplay1;
    public WorldUIToolkitDisplay codeDisplay2;
    public Transform numberPad;
    public Transform[] locationsNumber;
    public GameObject paperUI;
    public GameObject paperObj;
    public bool inputLocked;

    private string _enteredCode = "";
    private string _targetCode = "";
    private bool _paperVisible;
    private float _paperHideTimer;

    public string TargetCode => _targetCode;

    private void Start()
    {
        if (correctOrder == null || correctOrder.Count == 0)
        {
            int[] pool = (buttonValues != null && buttonValues.Length > 0)
                ? buttonValues
                : new[] { 1, 5, 10, 20, 30, 40, 50, 60, 70 };
            correctOrder = new List<int>(4);
            for (int i = 0; i < 4; i++)
                correctOrder.Add(pool[Random.Range(0, pool.Length)]);
        }

        if (numberPad != null && locationsNumber != null && locationsNumber.Length > 0)
        {
            Transform loc = locationsNumber[Random.Range(0, locationsNumber.Length)];
            if (loc != null)
            {
                numberPad.position = loc.position;
                numberPad.rotation = loc.rotation;
            }
        }

        if (paperObj != null && !paperObj.activeSelf)
            paperObj.SetActive(true);

        _targetCode = string.Join(" - ", correctOrder);
        if (codeDisplay1 != null) codeDisplay1.SetText(_targetCode);
        if (codeDisplay2 != null) codeDisplay2.SetText(_targetCode);
    }

    private void Update()
    {
        if (!_paperVisible) return;
        _paperHideTimer -= Time.deltaTime;
        if (_paperHideTimer <= 0f || Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(1))
            HidePaperCodeOnHUD();
    }

    public void ShowPaperCodeOnHUD()
    {
        if (_paperVisible)
        {
            HidePaperCodeOnHUD();
            return;
        }
        _paperVisible = true;
        _paperHideTimer = 6f;
        GameHUDController.Instance?.SetPaperCodeUI(true, _targetCode);
    }

    public void HidePaperCodeOnHUD()
    {
        _paperVisible = false;
        _paperHideTimer = 0f;
        GameHUDController.Instance?.SetPaperCodeUI(false, "");
    }

    public void InsertCoin()
    {
        if (registerUnlocked) return;
        UnlockRegister();
    }

    public void PressButton(int value)
    {
        if (registerUnlocked || inputLocked) return;
        _enteredCode += value.ToString();

        if (currentIndex < correctOrder.Count && value == correctOrder[currentIndex])
        {
            currentIndex++;
            if (currentIndex >= correctOrder.Count)
                UnlockRegister();
        }
        else
        {
            ClearButton();
        }
    }

    private void UnlockRegister()
    {
        registerUnlocked = true;
        inputLocked = true;
        var anim = GetComponent<Animation>();
        if (anim != null) anim.Play("CashRegisterOpen");
        HidePaperCodeOnHUD();
    }

    public void ClearButton()
    {
        currentIndex = 0;
        _enteredCode = "";
    }
}
