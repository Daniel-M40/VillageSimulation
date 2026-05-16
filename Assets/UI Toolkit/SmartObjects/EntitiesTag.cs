using UnityEngine;
using UnityEngine.UIElements;

public class EntitiesTag : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    private string entity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject parentObject;

    private void Start()
    {
        uiDocument = GetComponent<UIDocument>();

        // Get parent GameObject (the object this UI is attached to)
        if (transform.parent != null)
        {
            parentObject = transform.parent.gameObject;
        }
        else
        {
            Debug.LogWarning($"{name} has no parent object!");
            return;
        }

        // get a label from the UI document
        var root = uiDocument.rootVisualElement;
        var nameLabel = root.Q<Label>("EntityLabel");

        // Display parent’s name or custom entity string
        entity = string.IsNullOrEmpty(entity) ? parentObject.name : entity;
        nameLabel.text = entity;
    }

    // Update is called once per frame
    private void Update()
    {
    }
}