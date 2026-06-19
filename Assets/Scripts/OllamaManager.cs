using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class OllamaManager : MonoBehaviour
{
    public TextMeshProUGUI outputText;

    [System.Serializable]
    public class OllamaRequest
    {
        public string model;
        public string prompt;
        public bool stream;
    }

    [System.Serializable]
    public class OllamaResponse
    {
        public string response;
    }

    public void AskForHint()
    {
        FindObjectOfType<IdleHintPrompt>().HideNudge();
        StartCoroutine(SendPrompt());
    }

    IEnumerator SendPrompt()
    {
        OllamaRequest requestData = new OllamaRequest
        {
            model = "phi3:mini",

            prompt = "You are an eerie AI guide trapped inside a puzzle cave. The player is trying to open a locked purple wooden door. The room contains heavy lava stone cubes and wooden pressure plates. Give ONE short mysterious hint that nudges the player toward the solution without directly explaining it. Maximum 15 words.",

            stream = false
        };

        string json = JsonUtility.ToJson(requestData);

        Debug.Log(json);

        UnityWebRequest request = new UnityWebRequest(
            "http://localhost:11434/api/generate",
            "POST"
        );

        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);

        request.uploadHandler = new UploadHandlerRaw(bodyRaw);

        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("CONNECTED TO OLLAMA");

            string result = request.downloadHandler.text;

            Debug.Log(result);

            OllamaResponse response =
                JsonUtility.FromJson<OllamaResponse>(result);

            outputText.text = response.response;
        }
        else
        {
            Debug.LogError(request.error);

            outputText.text = "Error connecting to Ollama.";
        }
    }
}