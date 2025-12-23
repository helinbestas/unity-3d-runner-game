using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OdulEkrani : MonoBehaviour
{
    [SerializeField] TMP_Text skorText;   // Üstte: "Toplam skor: XX"
    [SerializeField] TMP_Text odulText;   // Altta: "X peynir, X fýstýk..."

    public void OdulAl()
    {
        float skor = karakterKontrol.score;

        // Üstteki skor yazýsý
        skorText.text = "Toplam skor: " + skor.ToString("f1");

        // Aþaðýdaki ödül mesajý
        if (skor < 5)
        {
            odulText.text = "Maalesef ödül kazanamadýnýz.";
        }
        else  if (skor < 20)
        {
            odulText.text = "2 peynir kazandýnýz!";
        }
        else if (skor < 30)
        {
            odulText.text = "5 peynir kazandýnýz!";
        }
        else if (skor < 45)
        {
            odulText.text = "2 peynir, 3 yer fýstýðý kazandýnýz!";
        }
        else if (skor < 60)
        {
            odulText.text = "5 peynir, 7 yer fýstýðý kazandýnýz!";
        }
        else if (skor < 80)
        {
            odulText.text = "10 peynir, 15 yer fýstýðý, 5 fýndýk kazandýnýz!";
        }
        else if (skor <= 100)
        {
            odulText.text = "14 peynir, 20 yer fýstýðý, 15 fýndýk kazandýnýz!";
        }
        else
        {
            odulText.text = "Wow! Rekor kýrdýn! Ultra ödül seni bekliyor!????";
        }
    }
    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
    }
}
