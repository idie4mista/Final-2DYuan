using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

public class ChecklistItemUI : MonoBehaviour
{
    [SerializeField] private Image _itemImage;
    [SerializeField] private Image _checkImage;
    [SerializeField] private Sprite _filledCheckSprite;

    public GameObject _requiredItem;

    // ------------------------------------------------------------------------
    public void SetItem (GameObject itemObject)
    {
        // Store the required itemObject in _requiredItem.

        // Change our item sprite to the itemObject's SpriteRenderer's sprite.

        _requiredItem = itemObject;
        if (_requiredItem != null && _itemImage != null)
        {
            SpriteRenderer spriteRenderer = _requiredItem.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                _itemImage.sprite = spriteRenderer.sprite;
            }

        }

    }

    // ------------------------------------------------------------------------
    public void FoundItem ()
    {
        if (_checkImage != null && _filledCheckSprite != null)
        {
            _checkImage.sprite = _filledCheckSprite;
        }
    }

}