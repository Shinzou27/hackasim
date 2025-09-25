using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ResetScene : MonoBehaviour
{
  [SerializeField] private InputActionReference reset;
  private void Update() {
    if (reset.action.ReadValue<float>() >= 0.99f)
    {
      SceneManager.LoadScene(0);
    }
  }
}