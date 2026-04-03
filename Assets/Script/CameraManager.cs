using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class CameraManager : MonoBehaviour
{
    [Header("UI Elements")]
    public RawImage display;
    public TMP_Text messageText;

    private WebCamTexture camTexture;

    public void OpenCamera()
    {
        if (camTexture == null)
        {
            // Standard mobile resolution
            camTexture = new WebCamTexture(1280, 720); 
            display.texture = camTexture;
            camTexture.Play();
            
            if(messageText != null) messageText.text = "Camera Active";
        }
    }

    public void CaptureImage()
    {
        if (camTexture != null && camTexture.isPlaying)
        {
            // 1. Create a new texture with the camera's dimensions
            Texture2D photo = new Texture2D(camTexture.width, camTexture.height);
            
            // 2. Copy the pixels from the camera to the texture
            photo.SetPixels(camTexture.GetPixels());
            photo.Apply();

            // 3. Create a unique filename using the current time
            string timeStamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string fileName = "photo_" + timeStamp + ".png";
            string path = Path.Combine(Application.persistentDataPath, fileName);

            // 4. Save to the device
            byte[] bytes = photo.EncodeToPNG();
            File.WriteAllBytes(path, bytes);

            // 5. Update the UI so you know it worked!
            if (messageText != null)
            {
                messageText.text = "Saved: " + fileName;
            }

            Debug.Log("Photo saved to: " + path);
            
            // Optional: Clean up memory
            Destroy(photo);
        }
        else
        {
            if(messageText != null) messageText.text = "Error: Camera not ready";
        }
    }
}