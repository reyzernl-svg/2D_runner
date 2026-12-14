using UnityEngine;

public class BoxSwitcher : MonoBehaviour
{
    public Transform firstBox;
    public Transform secondBox;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            SwapBoxes();
        }
    }

    private void SwapBoxes()
    {
        Vector3 tempPosition = firstBox.position;
        firstBox.position = secondBox.position;
        secondBox.position = tempPosition;
    }
}
