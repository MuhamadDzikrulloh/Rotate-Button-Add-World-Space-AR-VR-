using UnityEngine;
using UnityEngine.UI;

public class AddWorldPopup : MonoBehaviour
{
    private GameObject modelObject;
    private Canvas canvasPopup;

    void Update()
    {
        // Cek kalau model belum ketemu
        if (modelObject == null)
        {
            // Cari model berdasarkan Tag
            modelObject = GameObject.FindGameObjectWithTag("modelObject");

            if (modelObject != null)
            {
                // Cari Canvas di anak-anak model (termasuk yang belum aktif)
                canvasPopup = modelObject.GetComponentInChildren<Canvas>(true);

                if (canvasPopup != null)
                {
                    // Pastikan popup awalnya nonaktif
                    canvasPopup.gameObject.SetActive(false);
                    Debug.Log("Canvas Popup ditemukan: " + canvasPopup.name);
                }
            }
        }
    }

    // Fungsi untuk buka popup
    public void ShowPopup()
    {
        if (canvasPopup != null)
        {
            canvasPopup.gameObject.SetActive(true);
        }
    }

    // Fungsi untuk tutup popup
    public void HidePopup()
    {
        if (canvasPopup != null)
        {
            canvasPopup.gameObject.SetActive(false);
        }
    }
}
