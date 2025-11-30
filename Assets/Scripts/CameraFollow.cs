using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 10f;

    // Y eksenindeki takibi durdurmak için sabit Y pozisyonu belirliyoruz.
    public float fixedYPosition = 2f;

    // Kameranýn hedeften uzaklýðý (X ve Z kullanýlýr, Y göz ardý edilir).
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    // Kamera Sýnýrlarý (Sol ve Alt kaymayý engellemek için tutuluyor)
    public float minXLimit = 0f;
    public float minYLimit = 0f; // Artýk fixedYPosition'dan daha küçük bir deðer olmalý

    void LateUpdate()
    {
        if (target == null)
            return;

        // 1. Hedef Pozisyonu Hesapla:
        Vector3 desiredPos = new Vector3(
            target.position.x + offset.x,
            fixedYPosition,                 // ? Y pozisyonu için Penguen'in pozisyonu yerine SABÝT DEÐER kullanýlýr.
            offset.z
        );

        // 2. Sýnýr Kontrolleri Uygulama

        // X Kontrolü: Kameranýn belirlenen minXLimit'in soluna geçmesini engeller.
        desiredPos.x = Mathf.Max(desiredPos.x, minXLimit);

        // Y Kontrolü: Kameranýn sabit Y pozisyonunun (fixedYPosition) altýna düþmesini engeller.
        desiredPos.y = Mathf.Max(desiredPos.y, minYLimit);

        // 3. Kamerayý Sabit Hýzda Hedefe Taþý:
        transform.position = Vector3.MoveTowards(
            transform.position,
            desiredPos,
            smoothSpeed * Time.deltaTime
        );
    }
}