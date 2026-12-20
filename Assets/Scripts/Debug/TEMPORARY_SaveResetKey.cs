using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TEMPORARY_SaveResetKey : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        GameObject go = new GameObject("TEMPORARY_SaveResetKey");
        go.AddComponent<TEMPORARY_SaveResetKey>();
        DontDestroyOnLoad(go);
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.rKey.wasPressedThisFrame)
        {
            return;
        }
        string path = Path.Combine(Application.persistentDataPath, "save.json");
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        Debug.Log("TEMPORARY: save deleted " + path);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
