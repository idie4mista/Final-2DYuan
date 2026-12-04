using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    // Add member variables for all of the Text you'll need to update.
    [SerializeField] public float timeLeft;
    public bool timerOver;
    public TextMeshProUGUI timertext;
    public TextMeshProUGUI CommonText;
    public TextMeshProUGUI UncommonText;
    public TextMeshProUGUI RareText;
    // NOT verity list

    // public VERITY veritylst;


    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();

    private void Update()
    {
        if (timerOver)
        {
            if (timeLeft > 0)
            {
                timeLeft -= Time.deltaTime;
                UpdateTimerText(timeLeft);

            }
            else
            {
                timeLeft = 0;
                timerOver = false;
                UpdateTimerText(timeLeft);
            }

        }
    }

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.
        _checklistItems.Clear();
        foreach (var item in items)
        {
            ChecklistItemUI checklistItem = Instantiate(_checklistItemPrefab, _checklistParent);
            checklistItem.SetItem(item);
            _checklistItems.Add(checklistItem);
        }

    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
        foreach (var checklistItem in _checklistItems)
        {
            if (checklistItem._requiredItem == item)
            {
                checklistItem.FoundItem();
                break;
            }

            
        }


    }


    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        if (CommonText != null)
        {
            CommonText.text = "Common: " + commonPoints;
        }
        if (UncommonText != null)
        {
            CommonText.text = "Uncommon: " + uncommonPoints;
        }
        if (RareText != null)
        {
            CommonText.text = "Rare: " + rarePoints;
        }
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        timeLeft = Mathf.Max(timeLeft, 0);
        timertext.text = timeLeft.ToString("00.00s");
        
    }
}